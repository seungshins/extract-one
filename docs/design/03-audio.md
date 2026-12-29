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
