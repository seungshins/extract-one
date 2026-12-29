const assert=require('node:assert/strict'),fs=require('node:fs');
const {tree,ready,loot,bag,settle,build,parry}=require('./rules');
new Function(fs.readFileSync(__dirname+'/index.html','utf8').split('<script>')[1].split('</script>')[0]);
let b=new Set();
for(const n of tree){
 assert(ready(n,b),n.name);
 for(const k in n.cost)assert(loot[k][2]<=n.z,k);
 b.add(n.id)
}
assert.equal(b.size,36);
assert(ready(tree[5],new Set([4])));
assert(!ready(tree[6],new Set([1])));
assert.deepEqual([0,.6,.75,.8].map(r=>bag(0,r)),[16,20,26,0]);
assert(parry(180)&&!parry(181)&&parry(220,true)&&!parry(-1));
let s={active:true,size:26,tokens:0,stock:{},switchOn:true,pack:['코일']};
settle(s,false);assert.equal(s.size,16);assert.equal(s.tokens,0);assert.deepEqual(s.stock,{});
s.active=true;s.pack=['코일','구리선','구리선'];settle(s,true);settle(s,true);
assert.equal(s.tokens,3);assert(build(s));assert(!build(s));assert.equal(s.tokens,0);assert.equal(s.stock.코일,0);
console.log('PASS: syntax, 36 facilities, supply zones, branches, bags, parry, loss, extraction, build');
const elements={},clock={t:0};
function element(){return {children:[],append(x){this.children.push(x)},replaceChildren(){this.children=[]}}}
const ctx={document:{getElementById:id=>elements[id]??=element(),createElement:element},requestAnimationFrame:f=>clock.f=f,performance:{now:()=>clock.t}};
require('node:vm').runInNewContext(fs.readFileSync(__dirname+'/rules.js','utf8')+'\n'+fs.readFileSync(__dirname+'/index.html','utf8').split('<script>')[1].split('</script>')[0],ctx);
const tick=ms=>clock.f(clock.t+=ms);
function click(name){const btn=elements.actions.children.find(x=>x.textContent.startsWith(name));assert(btn&&!btn.disabled,name);btn.onclick();tick(0)}
click('출격');click('숲 진입');tick(900);click('패링');click('구리선');click('구리선');click('두 번째');tick(1001);assert(elements.hud.textContent.includes('출혈'));click('지혈');tick(2001);click('코일');click('차단기');click('남쪽');tick(3001);click('발전기');assert(elements.hud.textContent.includes('전력 ON'));
console.log('PASS: simulated UI raid through power restoration');
