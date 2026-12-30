# Extract One 작업 기준

작업 전에 MASTER_DESIGN.md를 읽는다. 원안, 제안, 검증 결과를 구분한다. 세부 기획은 docs/design/에, QA와 보완 이력은 docs/qa/에 회차별로 저장한다. 구현 → QA → 보완점 분석 → 보완 기획 → 재구현을 반복한다. 장기 설계 변경은 근거와 함께 마스터에 반영한다. MotionKit 작업 트리는 별도 관리한다.

Unity 작업은 docs/design/04-corridor.md와 docs/qa/002.md부터 확인한다. 사운드 작업 전에는 반드시 docs/design/03-audio.md, tools/audio.py, Notices/Credits.txt를 읽는다. 기존 후보와 채택 사유를 유지하고 실제 사용 소스·버전·시드·가공·라이선스·청음 결과를 기록한다. 게임 빌드 후 qa.ps1을 실행하고 화면과 소리는 별도 검증한다.
작업 전 TODO.md를 확인하고 구현·QA·잔여 과제를 회차별로 갱신한다. 문명 전환 영상은 배경과 세계관이 정립된 뒤 제작한다.
Unity 복도뷰의 최신 규칙은 docs/design/05-combat.md와 docs/qa/003.md가 우선한다.
최신 회귀 검사는 docs/qa/004.md에 기록한다. GUI와 질주는 05-combat의 004 규칙을 따른다.
장비와 반출 작업은 docs/design/06-inventory.md 및 docs/qa/005.md부터 007.md까지 확인한다. qa.ps1의 저장 검증에는 분리된 테스트 키를 유지한다.
v0.5의 출력은 Build-v05이며 008.md의 화면 전환 검사와 06-inventory.md의 기본 I키 및 수납 규칙을 우선한다.
009 이후 출력은 Build-v06, 수색 및 검격은 docs/qa/009.md 참조.
010 출력은 Build-v07이다. 지역 전환 수정 시 07-turbine.md와 010.md를 확인한다.
011 출력은 Build-v08이다. 08-civilization.md와 011.md, CampaignTests.cs에서 36개 시설 경로를 확인한다.
012 출력은 Build-v09이다. 012.md 및 DetailChecks.cs에서 수색 중 경고와 연속 공격을 확인한다.
013 출력은 Build-v10이다. 인벤토리는 06-inventory.md의 013 및 013.md를 우선한다.

014는 Build-v11, Mac-v11이다. docs/qa/014.md와 06-inventory의 v0.11을 우선한다.
015는 Build-v11p1 및 Mac-v11p1을 사용한다. 로컬 테스트는 EXE를 먼저 안내하고 배포용 설치 파일도 제공한다.
016은 Build-v12, Mac-v12, docs/qa/016.md를 기준으로 한다. 교역소는 Exchange.cs, 창 크기 보정은 WindowFit.cs에 있다.
017 출력은 Build-v12p1 및 Mac-v12p1이다. 기지 저장과 거래는 docs/qa/017.md 및 06-inventory의 v0.12.1을 우선한다.
018 로컬 수정 빌드는 Build-v12p2 및 Mac-v12p2이며 출격 직후 기지 접근과 창고 겹침 검증은 docs/qa/018.md를 참조한다.

## 019 · Build-v12p3 및 Mac-v12p3. 맨손 출격, 침수림 드롭과 공방은 docs/qa/019.md 참고.

020 · Build-v12p4, Mac-v12p4. 왼손 검과 보행 검증은 docs/qa/020.md 참조.

021 · Build-v12p5 및 Mac-v12p5. 설비, 무기, 소비품, 지면 검사는 docs/qa/021.md 참고.

## 022 · v0.12.6

Build-v12p6 및 Mac-v12p6. 사망 및 치료 재실행 포함 QA는 docs/qa/022.md 참고.

023 · Build-v12p7 / Mac-v12p7. 기지 구역은 docs/qa/023.md, 미구현 야외 전투 제안은 docs/design/10-reservoir.md 참조.
