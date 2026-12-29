const zones=['침수림','구도심','환승선','자동 공단','상층','중심부'];
const bags=[[16,20,26],[20,24,30],[22,26,32],[24,30,36],[28,34,40],[30,36,44]];
function bag(z,r){return r<.6?bags[z][0]:r<.75?bags[z][1]:r<.8?bags[z][2]:0}
const loot={고철:[1,25,0],구리선:[1,45,0],코일:[3,130,0],배터리:[2,180,0],판스프링:[1,75,0],광학계:[2,340,1],구동기:[3,480,2],냉각판:[2,520,3],렌즈:[2,720,4],위상핵:[3,950,5]};
// 시설, 선행 ID (| 중 하나, + 모두), 토큰, 납품, 효과. 각 지역 관문은 별도 임무 필요.
const tree=`발전기 - 3 구리선2,코일1 조명과전력
배전반 1 2 고철2 전력재배분
수동공방 1 2 판스프링2 석궁제작
의무실 1 2 배터리1 압박붕대
재봉대 4 2 고철1 약품주머니
중계소 3|4 4 구리선2 구도심지도
폐품분해기 6 3 고철3 부품회수
축전지 6+2 4 배터리2 예비전력
총몸선반 7+3 4 판스프링2 수제총
정찰안테나 6 3 광학계1 순찰예측
약제실 6+4 4 배터리2 진통제
정차신호기 9|10|11 6 코일2 환승선진입
정밀공방 12+9 5 광학계2 총구개조
훈련장 12 4 고철3 반격훈련
채굴기 12+8 6 배터리2 코인생산
외골격틀 12 6 구동기1 운반보조
교란실 12+10 6 광학계2 중계차단
화물선로 13|16|17 8 구동기2 공단진입
제련로 18 7 고철5 합금제작
이식실 18+11 7 구동기2 의수장착
냉각탑 18 7 냉각판2 발열감소
동력가방 19+16 8 배터리3 적재확장
자동수술대 20 8 광학계2 신경보조
동력로 21 10 코일3 상층승강기
광학병기대 24+13 9 렌즈2 레이저총
망막공방 24+20 9 렌즈1 열원감지
전력분배기 24+8 9 냉각판3 동시가동
위장막 24+17 10 렌즈2 스캔회피
기계정비소 24+19 10 구동기3 드론수리
공중선착장 25|26|27|28|29 12 배터리4 중심부진입
위상가공대 30 12 위상핵1 관통날
군집제어기 30+29 13 위상핵2 정찰드론
신경동기화실 30+26 13 렌즈3 보조슬롯
열회수기 30+25 14 냉각판4 연속발사
도시관제실 31 15 광학계4 출구예측
광역송전망 35 18 위상핵3 하층전력복구`.split('\n').map((s,i)=>{
 const [name,pre,t,c,effect]=s.split(' ');
 return {id:i+1,z:Math.floor(i/6),name,pre,t:+t,cost:Object.fromEntries(c.split(',').map(x=>[x.slice(0,-1),+x.at(-1)])),effect}
});
function ready(n,b){return (!n.z||b.has(n.z*6))&&(n.pre==='-'||n.pre.split('|').some(a=>a.split('+').every(k=>b.has(+k))))}
function parry(ms,skill=false){return ms>=0&&ms<=(skill?220:180)}
function settle(s,win){
 if(!s.active)return;
 s.active=false;
 if(win){
  for(const k of s.pack)s.stock[k]=(s.stock[k]||0)+1;
  s.tokens+=s.switchOn?3:0;
  s.mission ||= s.switchOn;
 }else s.size=16;
 s.pack=[];
}
function build(s){
 if(s.active||s.power||!s.mission||s.tokens<3||(s.stock.구리선||0)<2||!s.stock.코일)return false;
 s.tokens-=3;s.stock.구리선-=2;s.stock.코일--;s.power=true;return true
}
if(typeof module!=='undefined')module.exports={tree,ready,parry,settle,build,bag,loot};
