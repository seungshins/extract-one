# 03 · 사운드 리서치와 채택 시험

공식 문서 검토 단계다. 설치·생성·청음 및 실제 성능 측정은 아직 하지 않았다.

|후보와 1차 자료|용도와 판단|
|---|---|
|[MOSS-SoundEffect v2](https://huggingface.co/OpenMOSS-Team/MOSS-SoundEffect-v2.0)|Apache-2.0 표기. 텍스트에서 48kHz, 최대 30초 효과음 생성. 비어 있는 역사·철판 끌림·물 튀김 우선 시험. 로컬 RTX 5070 Ti 16GB에서 최대 VRAM과 생성 시간 측정 필요|
|[FoleyKit](https://github.com/rudqlsdla/foleykit)|코드 MIT, 렌더 음원 CC0. 합성식과 시드로 반복 변형 가능. 인벤토리·금속 스위치·보조 타격음 후보|
|[rFXGen](https://github.com/raysan5/rFXGen)|소스 zlib/libpng. 짧은 경고음·스캔음의 수동 조형에 적합|
|[Steam Audio](https://github.com/ValveSoftware/steam-audio)|Apache-2.0 공간 음향 SDK. 벽 차폐와 공간 반사를 엔진 선정 후 검토|
|[Sonniss GDC](https://sonniss.com/gameaudiogdc/)|게임에 활용 가능한 녹음 라이브러리. 공개 소스와 구별한다. 원본은 별도 보관하고 AI 학습에 쓰지 않는다|
|[MMAudio](https://github.com/hkchengrex/MMAudio)|영상 동기화에 유용하나 코드는 MIT, 체크포인트는 CC BY-NC 4.0이라 출시용 제작 경로에서 제외|
|[Stable Audio Open](https://huggingface.co/stabilityai/stable-audio-open-1.0)|최대 47초 스테레오. 별도 상업 조건 확인이 필요해 보류|

## 첫 청음 시험

1. 패링은 짧은 칼 접점과 긴 금속 울림, 장갑 도탄은 둔한 충격과 옆으로 튀는 파편음으로 분리한다. 급습은 잎사귀와 숨소리를 먼저 배치한다.
2. 발사는 기계 작동·폭발·거리별 꼬리·탄착을 나눈다. 무기 변경 시 공통 레이어를 재사용한다. 채굴기와 역의 전기음은 경보가 울리면 감쇠한다.
3. 이벤트당 4개 변형을 같은 체감 음량으로 비교한다. MotionKit 프레임에 맞춰 접점 오차 1프레임 이내를 목표로 한다. 10회 무작위 청취에서 패링과 도탄을 8회 이상 구별하고 연사 중 전조가 묻히지 않는지 기록한다.
4. 원본·가공본·배포본을 분리한다. 이벤트 ID, 원본 링크, 버전, 권리 조건, 프롬프트·시드, 길이, 접점 시각, 반복 여부, 승인 상태를 보관한다. 채택 전에는 배포 묶음에서 제외한다.

## 첫 Unity 적용 기록 · 침수림

FoleyKit 0.3.0 채택. 코드 MIT, 출력 CC0. 생성한 파일 9개는 Game/Assets/Resources에 보관한다. 도구 재생성 시 FoleyKit 소스의 src를 PYTHONPATH에 넣고 numpy, scipy, soundfile 설치 후 저장소 루트에서 python tools/audio.py를 실행한다. seed 41, 24비트 WAV, 말단 40ms 페이드. 게임은 마스터 볼륨을 바꾸지 않고 개별 재생 게인과 피치로 변형한다. M 키는 게임 오디오만 끈다.

|이벤트|FoleyKit ID|재생 설계|
|---|---|---|
|숲|nature.forest_dawn|12초 반복, 0.17|
|이동|nature.steps_leaves|240ms, 일반 0.32·은밀 0.08|
|순찰|nature.bush_rustle|600ms, 0.8|
|급습|game.sword_draw|0.64|
|검격|game.sword_swing|방어 0.45·반격 0.65|
|패링|game.sword_clash + game.parry_ting|동시 재생 0.88·0.65|
|피해·제압|game.mace_hit|1.0·0.8|
|탈출|mecha.train_horn|0.55|

생성 파형은 모두 비무음이다. 실행 검사는 청취 품질을 보증하지 않는다. 다음에는 반복 이음새·전조 마스킹·패링/도탄 블라인드 구별을 점검한다. MOSS와 Steam Audio 등 위 후보는 별도 평가가 끝날 때까지 미적용이다.

## 두 번째 Unity 적용 · 전투와 수색

FoleyKit 0.3.0 CC0 10종 추가. tools/audio.py의 P0 표에서 ID·시드·길이를 재현한다. 일반 방어는 shield_block, 반격은 heavy_axe_swing과 punch_hit, 몸체 타격은 punch_hit과 sword_clash를 겹친다. twig_snap은 후방 추적, dash는 도약·회피, land는 착지, steps_gravel은 교차 발소리, ricochet은 검끝 예고, leaves_rustle은 수색, armor_fall은 쓰러짐에 쓴다. 재생 채널 12개로 피치 간섭을 줄이고 접근 방향을 좌우로 구별한다. 충돌·나뭇가지·검끝 신호 때 환경음을 잠시 낮춘다. 생성 피크와 실행 경로 확인. 실제 청음 비교는 TODO에 남긴다.

004 수정. 검끝 고음 게인 0.22→0.68, 같은 순간의 휘두르기는 0.40→0.27. 검끝이 처음 밝아지는 시점과 패링 허용 구간 시작을 동기화했다.

## 009 · 수색 중 접근음
OpenAI Sound 신규 효과 raiderCall. 생성 1.1초, 별도 시드·버전 미지정. FoleyKit의 CC0 표기와 구분한다. 원본 WAV는 프로젝트 상위 폴더에 보존한다. tools/raider.py로 모노 합산, 피크 26000, 꼬리 정리 및 양끝 페이드. 48 kHz 16 bit 0.627초 단발. 원본 및 편집본 청음에서 짧은 기합을 확인했다. 게임 내 동시 재생은 청음 미검증.

생성 설명 — Isolated video game vocal sound effect. One short fierce nonverbal attack yell from a gritty adult male raider, explosive raspy guttural onset immediately, a single forceful breath lasting half a second, then silence. Dry close mono recording. No words, no other sounds, no music or reverb.

적별 첫 추격·급습에 한 번 재생한다. 순찰과 추격 발걸음은 FoleyKit stepB와 steps_leaves를 낮은 음높이로 교대한다. 거리별 게인과 좌우 패닝을 적용하고 가방이 열리면 위협음을 19% 높이며 환경음을 줄인다. 패링은 기존 chime 신호에 맞춘다.

## 012 · 접근음과 대응
tools/footfalls.py는 기존 FoleyKit 0.3.0 CC0 steps_gravel(33), steps_leaves(41)에 land(4)를 0.64배로 더하고 모노로 압축한다. 44.1kHz 16비트 220ms 단발 두 종. 발소리 단독 청음 완료. 적 발소리는 이동 주기마다 좌우 패닝과 거리 게인을 적용한다. 가방을 열면 발소리 1.28배, 위협음 1.12배, 수색음 0.35배, 숲 환경음 0.042 이하. 수색으로 접근하는 적은 첫 인지 때 기합을 낸다. 실제 플레이에서 다른 소리와 섞일 때의 판별률은 미검증.
## 014 관제 AI
사용자가 승인한 비공개 한국어 합성 음성 하나로 OpenAI Sound에서 직접 생성했다. 실존 성우 녹음이나 CC0 라이브러리로 분류하지 않는다. 원본과 음성 식별자는 저장소 밖에 유지한다. tools/overseer.py에 25초 원본의 편집 구간과 48kHz 모노 변환, 46Hz 변조와 짧은 반사음 설정을 보관한다. 발음이 불명확한 고철 대사는 제외했다. Overseer0~4 순찰 대사, 5~6 급습용 발췌. Raid.Announce가 등장 방향과 전투 유형에 따라 선택한다. 초반 수색 시 기존 인간 경고 유지. Floodline.Speak에서 좌우 정위, 공격 직전과 타격 순간 감쇠. 실기기 전투 중 가청성과 대사 반복 빈도는 추가 청취 대상.

## 035 · 야외 총기
python tools/yard_audio.py로 48 kHz 모노 효과음을 생성한다. yardCrack과 yardBurst는 각각 카빈과 연사 소총, yardEnemy는 좌우 위치를 반영한 적 사격, yardHit 및 yardPing은 적중과 장애물 충돌, forgeClick은 결합과 경고에 사용한다. 실기 청음 시 연사 도중 적 신호가 묻히는지 확인한다.
0.14.1부터 순찰 권총 yardSide, 사냥 소총 yardHunt, 레이저 소총 yardPulse를 구분한다. tools/yard_audio.py의 합성음이다.

## 040 · 포격 경보
MotionKit의 OpenVFX 카탈로그에서 CC0 alarm-trigger-klaxon-01 원본을 사용했다. 원본 PCM 44.1 kHz 스테레오, 1.26초. 합성 시드와 추가 가공 없음. 단독 청음에서 두 번 울리는 소리를 확인했다. 재생 게인 0.31. 기차 경적은 반출과 열차 시퀀스에 유지한다. 전장 내 동시 재생 청음은 별도 과제다.


## 042 · 수색과 발걸음
OpenAI Sound generate_audio 원본 3개, 버전과 시드 미제공. 별도 외부 녹음 라이브러리 사용 없음. OpenAI 출력물 이용 조건 적용. 48 kHz mono PCM16으로 합산 후 앞뒤 페이드와 고역 완화. 발걸음 2.6초의 0.06, 0.65, 1.29, 1.91초부터 530ms씩 교대. 4초 옷 주머니에서 0.33~0.70초와 1.57~2.65초 연결, 재열기는 1.72~2.47초. 물건 확인은 열쇠 1.2초 중 0.055~0.55초. 청음에서 부드러운 발뒤꿈치와 잔돌, 주머니 여밈, 짧은 금속음을 확인했다. 적 경고음과의 실기 혼합 검수는 남음.

## 042 · 환경음
OpenAI Sound generate_audio로 생성한 서버 기계음과 환기음. 버전과 시드 미제공, OpenAI 출력물 이용 조건 적용. 18초 스테레오 소스에 마지막 1초와 첫 1초를 교차 혼합해 17초 루프로 편집. 침수림 지상에만 기존 forest_dawn 적용. 상층은 별도 바람 소스 생성 실패로 RailAir 피치를 올리고 볼륨을 낮춤. 원본 초반 청음에서 낮은 공명과 환기 소리를 구분함.

## 042 · 검과 탐색곡
OpenAI Sound generate_audio, 시드와 버전 미제공, OpenAI 출력물 이용 조건 적용. 검격 원본 0.68초와 2.1초부터 각각 550ms 발췌. 강타는 36.3 kHz 재생으로 낮춤. 짧은 마찰음과 타격 전 공기음을 확인했다. 오리지널 AfterRain은 64초 중 앞뒤 4초를 교차 혼합해 60초로 편집했다. 피아노와 저음 현악의 연결부를 청음했다. 위협 신호 때 목표 볼륨 0.032, 교전 중 0.061, 탐색 0.13, 기지 0.17.

## 043 · 설정 믹스
기본 음악 레벨 80%에서 탐색 시 0.312, 기지 0.368. 교전 및 경고 때 낮추고 디스플레이 및 사운드 탭에서 조정한 값을 즉시 미리 듣는다. M 음소거는 전체 볼륨 설정과 독립적이다.

045 • 마을 AfterRain 유지. 프롤로그 Overture, 복도와 야외는 같은 ACT의 Battle0~5를 이어 재생한다. 침수림 첼로와 목재 타악기, 구도심 피아노, 환승선 스피카토, 공단 금속 타악기, 상층 하프와 현, 중심부 오르간과 금관을 의도했다. 각 60초, OpenAI Sound 오리지널 생성. 태스크 ID는 Notices/Credits.txt, 시드와 모델 버전 미제공. 원본과 dat는 로컬 .deps에 보관. tools/score44.py로 음량 조정 및 양 끝 페이드, Unity 스트리밍. 곡 전환은 감쇠 후 재생한다. 교전 볼륨 .29, 위협 음성 시 .10. 청음과 반복 경계는 추가 플레이 평가 대상.

047 / Original synthetic Korean cast and inventory sound by OpenAI Sound, approved private voices.
Narrator 6b35285d517f73adc58b5facd7b6c750 + 6b3528cbfc7c895db4d0c2a9d0f6ee37
Seoyun 6b3528e5b8c8f5f0b2090dc01412bee6
Technician 6b35287ab48b47ee838d5abd1d1f93db
Central AI 6b352889150ef6e958d09221587088da + 6b3528d879c0bc2291435b9c7d74fa0b
Overseer 6b352381f85e70455f75ce535367d674
Item placement 6b35272c0e795f3acd7e38649598352f
Original scene, facility, annex, key and crescent illustrations via OpenAI ImageGen.


## 047

한국어 합성 음성 4역. 원본 청취 후 2068년, 서윤의 퇴근길, AI의 복직 제안을 재녹음했다. 최종 WAV에서 첫 연도와 마지막 질문, 기술자의 두 문장, 방수문 거부를 확인했다. 설명 구간의 균일한 운율과 마지막 낮은 대사의 기기별 가독성은 추가 청취 대상이다. 생성 시드 및 세부 모델은 미제공. tools/dialogue47.py 및 tools/command47.py로 편집한다.


## 048–050 · 대사와 악곡 검수

048–050 | OpenAI Sound. Original synthetic performances using four approved private voices.
Intro48 6b352be724f6b0218a26af4efbd45648
Loss48 6b352c72a73da3499efd3b92d6f4240c
Tech48 6b352c7f079e4ba44b45ba713c9d6643
Ticket48 6b352d3ea825e2bc91a3396bd88a594f
Story49 6b352e2b82174654afb6f5bee3581b55
Code49 6b352e9396c1493c698f6e4ffbef2e33
City49 6b352ed600b1b0b41b672b6a9d9c3cd5
Office49 6b352fac99d7c892aacd007d0d2a896a
Director49 6b353013135d7ce7a3ac1aef92f3d30e
Cry49 6b353028a04ca97f0cc3fc9cf3dd8bf2
Win49 6b353062a7fcb768bcc3145aa7a73389
Choice50 6b35314baa159fcc65f91fe8751f85d7
Original epilogue and credits music via OpenAI Sound
Requiem50 6b353120f3c26a259ddb5e4e813c3780
Credits50 6b35313822c733d2c5204200f0c6e806
Scene panels, performance frames and boss modules by OpenAI ImageGen.

원본 WAV와 서명 DAT는 비공개 .deps에 유지한다. 별도 모델 버전과 시드 미제공. 프로젝트용 신규 합성물이며 외부 음원이나 악보를 쓰지 않았다. 도구의 별도 오픈소스 라이선스는 확인되지 않았다. dialogue47.py에서 근접 저역과 자음 대역을 누르고 초기 반사를 소량 섞었다. 서윤은 047의 첫 연기를 유지하고 -3 dB 조정했다. 연도, 박수 끝말, 징수청 발음과 외침을 재청취했다. Choice50 앞의 잘못 생성된 음절을 잘라냈다. 기계 안내음은 변조와 지연, 크레딧은 별도 60초 곡으로 구성했다. 무음 자동 검사는 기기별 청음을 대체하지 않는다.

051 · 기존 승인된 주인공 음색으로 Sound 한국어 재녹음. 발표, 징수청, 저 위에, 결말 순으로 audiogen_6b3534558b6fc3d0c1e0a4df0bc99a64 / audiogen_6b3535116d08d8bff942372f2b208d57 / audiogen_6b35355bccaf0b56737bea4c9d9b1fd5 / audiogen_6b3535c6f1c305a6aba50d6e3bd83d97. 발음이 불분명했던 관리 권한은 수문 제어로 풀었다. Coda50 PCM 스트리밍, 검수본 AAC 320 kbps 48 kHz. 음악 원곡 유지.

053 · 기존 승인된 주인공 배역의 Sound 재녹음. ACT 2 audiogen_6b3539ccfc473ec7255ac5f8c21e041f, ACT 5 audiogen_6b353aaa39a3081a1837c3532fa80b90, ACT 6 audiogen_6b353b48b36d5ac5e0f0bc42094ebd92 및 audiogen_6b353ee07742792b5ac94c3e4ffef95e, ACT 3 및 결말 audiogen_6b353d2b4f326eac12b18899e8614638, 마지막 두 줄 audiogen_6b353fe3ca1bcc49b664dba6e83ad9a5. 중앙 AI는 고정 주파수 보코더로 처리한다. 코어의 고장 안내는 Windows Heami Desktop의 합성음으로 전환해 반복을 끊는다. 마지막 금속 신호는 감쇠하는 부분음 세 번이다. 음악은 대사에 맞춰 일부 구간 6dB 감쇠한다.

056 · tools/space57.py, NumPy 48 kHz mono PCM16, seed 5701. 상층은 RailAir 가속 대신 저역 돌풍과 고역 바람을 분리한 SkyWind. 발전소·의료동·제작소·통신소·물류동은 각각 Dynamo, Clinic, Lathe, Relay, Hoist. 연구동은 기존 CoreHum. 포격은 yardHunt 대신 저역 충격과 잔해를 시간차로 섞은 SalvoBoom. 효과음 및 환경음 버스 유지. 직접 합성, 실기 청음 보류.

058–059 · NearMiss는 통과 시 하강하는 공기음, WaveThrow와 WaveBreak는 장풍 발사와 반사 명중음이다. StoneChip과 TimberChip은 서로 다른 대역의 감쇠 잡음이다. tools/space57.py, 48 kHz 16-bit, 동일 시드 5701. 최대 절댓값은 각 0.798, 0.920, 0.839, 0.711, 0.776. 실제 사용자 출력 장치 검수 전이다.
