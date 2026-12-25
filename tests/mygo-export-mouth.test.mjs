import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import test from 'node:test';
import vm from 'node:vm';

const controller = readFileSync(new URL('../browser/mygo-mouth.js', import.meta.url), 'utf8');
const renderer = readFileSync(new URL('../browser/render.js', import.meta.url), 'utf8');

function speechFixture(group = []) {
  const levels = new Map();
  const textures = [];
  let modelMouth = 0;
  let beforeModelUpdate;
  const live = { key: 'live', sourceType: 'live2d', pixiContainer: { children: [{ internalModel: {
    coreModel: { setParamFloat: (_id, value) => { modelMouth = value; } },
    on: (_name, callback) => { beforeModelUpdate = callback; },
  } }] } };
  const image = { key: 'image', sourceType: 'img', uuid: 'mouth-image' };
  const target = 'live+gltf+image';
  let members = group;
  const stage = {
    figureObjects: [live, image],
    getStageObjByKey: key => stage.figureObjects.find(object => object.key === key),
    setModelMouthY: (key, value) => {
      for (const id of key === target ? members : [key]) levels.set(id, value);
    },
    getCurrentMouthValue: key => levels.get(key) ?? null,
    resetMouthY: key => stage.setModelMouthY(key, 50),
    performMouthSyncAnimation: (key, _item, state) => {
      if (key === 'image' || key === target && members.includes('image')) textures.push(state);
    },
  };
  stage.resetMouthY = key => key === target ? stage.setModelMouthY(key, 50) : levels.delete(key);
  const imageAnimation = { targetId: 'image', mouthAnimation: { open: 'open', halfOpen: 'half', close: 'closed' } };
  const context = vm.createContext({ performance: { now: () => 100 }, __wgProbe: {
    adapter: { id: group.length ? 'lovelive' : 'mygo' },
    core: { gameplay: { pixiStage: stage } },
    stageManager: { getCalculationStageState: () => ({ figureAssociatedAnimation: [imageAnimation] }) },
  } });
  vm.runInContext(controller + '\ninstallMygoExportMouth()', context);
  return { stage, levels, textures, context, release: key => {
    members = members.filter(id => id !== key);
    levels.delete(key);
    context.__mygoReleaseExpressionMouth(key);
  }, renderExpression: value => {
    modelMouth = value;
    beforeModelUpdate?.();
    return modelMouth;
  } };
}

test('shared controller uses native speech and restores the MyGO Live2D closed-mouth state', () => {
  const { stage, levels, context, renderExpression } = speechFixture();
  context.__exportSetSpeechMode('live', false);
  stage.setModelMouthY('live', 80);
  stage.setModelMouthY('other', 99);
  context.__exportRefreshMouth();
  assert.equal(renderExpression(1), 0.6);
  assert.equal(levels.has('other'), false);
  context.__exportSetSpeechMode('live', true);
  context.__mygoApplyLip({ target: 'live', active: true, value: 1 });
  assert.ok(renderExpression(1) < 1);
  context.__mygoApplyLip({ target: 'live', active: false, value: 0 });
  assert.equal(levels.has('live'), false);
  assert.equal(renderExpression(1), 0);
});

test('shared controller releases glTF speech and restores the static closed-mouth image', () => {
  const { context, levels, textures } = speechFixture();
  context.__exportSetSpeechMode('gltf', true);
  context.__mygoApplyLip({ target: 'gltf', active: true, value: 1 });
  assert.ok(levels.get('gltf') > 50);
  context.__mygoApplyLip({ target: 'gltf', active: false, value: 0 });
  assert.equal(levels.has('gltf'), false);
  context.__exportSetSpeechMode('image', true);
  context.__mygoApplyLip({ target: 'image', active: true, value: 1 });
  context.__mygoApplyLip({ target: 'image', active: false, value: 0 });
  assert.deepEqual(textures, ['half_open', 'closed']);
});

test('one authored envelope opens and closes the stage members including after one member leaves', () => {
  const ids = ['live', 'gltf', 'image'];
  const { stage, context, levels, textures, renderExpression, release } = speechFixture(ids);
  // A literal object with the full target name must not hide the stage's member textures.
  stage.figureObjects.push({key: 'live+gltf+image', sourceType: 'img', uuid: 'literal-entity'});
  vm.runInContext(renderer.slice(renderer.indexOf('globalThis.__exportCreateLipSampler='), renderer.indexOf('globalThis.__installNativeRendering=')), context);
  const target = 'live+gltf+image';
  context.__exportSetSpeechMode(target, false);
  stage.setModelMouthY(target, 80);
  stage.setModelMouthY('unrelated', 99);
  assert.deepEqual([...levels], ids.map(id => [id, 80]));
  context.__exportRefreshMouth();
  assert.equal(renderExpression(1), .6);

  context.__exportSetSpeechMode(target, true);
  const lipsAt = context.__exportCreateLipSampler([{target,atMs:0,endMs:40,values:[1,1],peak:1}]);
  for (const lip of lipsAt(0)) context.__mygoApplyLip(lip);
  for (const id of ids) assert.ok(levels.get(id) > 50);
  release('gltf');
  for (const lip of lipsAt(20)) context.__mygoApplyLip(lip);
  assert.equal(levels.has('gltf'), false);
  for (const lip of lipsAt(40)) context.__mygoApplyLip(lip);
  assert.deepEqual([...levels], [['live', 50], ['image', 50]]);
  assert.equal(renderExpression(1), 0);
  assert.equal(textures.at(-1), 'closed');
});

test('an expression change releases its single-target envelope until the next voiced line', () => {
  const { context, levels, release, renderExpression } = speechFixture();
  const lip = { target: 'live', active: true, value: 1 };
  context.__exportSetSpeechMode('live', true);
  context.__mygoApplyLip(lip);
  context.__exportRefreshMouth();
  assert.ok(renderExpression(1) < 1);
  release('live');
  context.__mygoApplyLip(lip);
  assert.equal(levels.has('live'), false);
  assert.equal(renderExpression(1), 1);
  context.__exportSetSpeechMode('live', true);
  context.__mygoApplyLip(lip);
  assert.ok(levels.get('live') > 50);
});

test('a new grouped envelope supersedes a member’s earlier single-target closed state', () => {
  const { context, levels, renderExpression } = speechFixture(['live', 'gltf', 'image']);
  context.__exportSetSpeechMode('live', true);
  context.__mygoApplyLip({ target: 'live', active: true, value: 1 });
  context.__mygoApplyLip({ target: 'live', active: false, value: 0 });
  context.__exportRefreshMouth();
  assert.equal(renderExpression(1), 0);
  context.__exportSetSpeechMode('live+gltf+image', true);
  context.__mygoApplyLip({ target: 'live+gltf+image', active: true, value: 1 });
  assert.equal(levels.get('live'), 77.5);
  assert.equal(renderExpression(1), .55);
});

test('an old envelope cannot override simulated speech to the same authored target', () => {
  const { stage, context, levels } = speechFixture();
  const lip = { target: 'live', active: true, value: 1 };
  context.__exportSetSpeechMode('live', true);
  context.__mygoApplyLip(lip);
  context.__exportSetSpeechMode('live', false);
  stage.setModelMouthY('live', 65);
  context.__mygoApplyLip(lip);
  context.__mygoApplyLip({ ...lip, active: false });
  assert.equal(levels.get('live'), 65);
});

test('a superseded envelope stays released after a third line changes the target', () => {
  const { stage, context, levels } = speechFixture(['live', 'gltf', 'image']);
  const target = 'live+gltf+image';
  const lip = { target, active: true, value: 1 };
  context.__exportSetSpeechMode(target, true);
  context.__mygoApplyLip(lip);
  context.__exportSetSpeechMode(target, false);
  stage.setModelMouthY(target, 65);
  context.__mygoApplyLip(lip);
  context.__exportSetSpeechMode('new', false);
  context.__mygoApplyLip(lip);
  assert.equal(levels.get('live'), 50);
  context.__mygoApplyLip({ ...lip, active: false });
  context.__exportSetSpeechMode(target, true);
  context.__mygoApplyLip(lip);
  assert.equal(levels.get('live'), 77.5);
});
