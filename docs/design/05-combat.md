# 05 · 침수림 v0.2 플레이 규칙

이 문서가 04의 초기 조작·시각 규격을 대체한다. 원래 숲 배경은 유지한다. R은 진행 중인 짐을 포기하고 재시작하므로 주의한다.

## 두 경로

- 수색 우선. 바위 앞 가방에서 정지하고 F를 누른다. 조사 2.1초 뒤 1이나 2를 누르면 0.32 + 물품 칸 × 0.21초 후에 가방으로 이동한다. F를 다시 누르거나 이동·피격·행동 전환 시 중단한다. 조사 중 실시간으로 노출된다. 짐을 챙겨 왼쪽 입구로 돌아가 3초 머무르면 조기 반출한다.
- 탐사 우선. A/D 이동, 왼쪽 Shift 달리기. 바위 중앙에서 S를 눌러 첫 순찰을 보낸다. 고목과 쓰러진 나무에서 도약과 근거리 매복이 순서를 바꾼다. 적 시체 F 조사에는 1.65초가 필요하며 후속 구역이 남아 있으면 첫 시체 수색 중 추적자가 한 번 접근한다. 세 구역을 지나 동쪽 수문에서 3초 버틴다.
- Tab은 가방과 창고를 보여 주며 시간을 멈추지 않는다. 7개 품목과 16칸. 금액은 평가액이다. 매각·납품과 토큰 환전은 미연동이다. 사망하면 현장 짐이 사라진다. 반출품은 로컬 PlayerPrefs에 종류별로 저장한다. 일반 출격만 저장하고 QA는 저장소와 분리한다.

## 검술

J 또는 좌클릭으로 일반 공격 34, 적 체력 90. Space 또는 우클릭을 유지하면 기력 22를 써서 막는다. 충돌 직전 180ms 안에 방어를 시작하면 패링한다. 별도의 게이지 없이 어깨와 칼의 움직임, 검끝 빛과 고음으로 알린다. 자세 붕괴 1.18초 중 공격이 적중하면 104 피해. K로 회피한다. 지연 공격과 연속 공격을 구별한다. 피격 38, 초당 2 출혈, 정지 H 2초 지혈. P 정지, M 음소거, Esc 종료.

참고한 원리 — [Sekiro 공식 가이드](https://support.activision.com/content/atvi/support/web/zh_cn/sekiro/articles/sekiro-shadows-die-twice-game-mechanics.html)의 공격과 받아내기, [Dark Souls III 매뉴얼](https://www.fromsoftware.jp/manual/darksouls3/ps4/action2.html)의 방어 후 독립 공격, [Ghost of Tsushima 가이드](https://www.playstation.com/en-us/editorial/ghost-of-tsushima-beginners-guide/)의 시청각 신호와 유지 방어, [Rise of the Ronin 개발자 글](https://blog.playstation.com/2024/02/23/rise-of-the-ronin-inside-team-ninjas-diverse-weapons-and-combat-styles/)의 기력과 빈틈. 수치와 동작은 자체 시험안이다.

## 제작

ArtSource에 새 캐릭터 2종과 환경 원본 2장을 보존한다. MotionKit 옆의 extract-one에서 python tools/motion.py를 실행한다. animation_lab.split과 Spritegen 슬라이서로 파츠를 분리한다. Unity Body.cs가 어깨·팔꿈치·손·골반·무릎·발목을 연결하고 보행 거리와 자세에 따라 관절을 계산한다. G로 기본·배낭·장갑 외형을 바꾼다. 외형 실험이며 장비 효과는 추후 연결한다. 바위·고목·쓰러진 통나무·폐교각을 화면 앞에 두어 몸을 가린다. NVIDIA 상자는 이번 숲에서 제외하고 향후 공단에 재사용한다.
