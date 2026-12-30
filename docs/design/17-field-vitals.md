# 037 · 캐릭터 비율과 공통 전투 HUD

## 관찰과 수정
마당의 인물은 가로 0.62, 세로 0.51로 축소되어 상체가 눌리고 무릎이 깊이 접혔다. 무장 인물은 0.68 등비로 맞추고 골반을 높였다. 비무장 상태에서는 기존 복도 리그를 0.65 등비로 그리며 실제 이동 거리에 맞춰 보행을 진행한다.

마당 카메라만 1.19배 확대한다. 조준 기준은 발에서 60 위이며 마우스와 수색 위치에 역변환을 적용한다. 시야가 좁아진 만큼 화면 밖 사격 준비 방향을 표시한다. 지도 안내는 수색 안내보다 위에 둔다.

## HUD
복도와 마당에서 왼쪽 위 같은 위치에 루비 심장과 번개가 달린 황동 틀을 쓴다. 체력과 스태미나는 각각 25 단위 눈금과 동적 색상으로 구분한다. 체력 25 이하에서는 심장에 맥동을 추가했다. 장비와 가방 버튼은 기존 복도 배치를 유지한다.

## 제작 기록
Game/Assets/Resources/VitalFrame.png · OpenAI image_gen · transparent_background true
One beautiful wide horizontal double meter survival roleplaying video game HUD sprite on transparent background, 3:1 landscape canvas. A SINGLE cohesive compact artifact centered spanning full width. At far left a large round blackened brass and copper medallion with a faceted luminous dark ruby heart inset. Extending rightwards from behind that heart two perfectly straight long parallel EMPTY black recessed horizontal gauge channels, top health well thicker and bottom stamina well thinner. Both empty channels same length, wide flat unbroken pure near black interiors, clean rectangular openings with thin ornate gold bevels, a tiny turquoise lightning bolt seal beneath ruby. Distressed brass end caps, forest green patina, subtle screws, tasteful rugged post-apocalyptic fantasy, fine realistic painterly RPG inventory art, crisp front view. Absolutely no letters no text no numbers no fill inside either black meter, no decorations over meter interiors. No other elements.

## 038 · 0.14.3
체력 프레임은 종전의 84%로 축소하고 숫자는 기존 대비 약 89% 크기로 유지한다. 처음에는 FHD 창 모드로 시작하고 사용자가 저장한 video.w/h/full/ui 설정을 복원한다. 실제 모니터 작업 영역과 창 테두리를 기준으로 맞춘다.

침수림과 징수청은 원본의 비정규 크기를 그대로 유지하고 압축을 끈다. SkyDock은 기준으로 유지한다. EastStrip, DeepStrip, HighStrip은 각 장면의 세로 정보량이 적으므로 화면 표시 전에 큐빅 보간과 주변 색 범위를 넘지 않는 대비 보정을 사용한다. 저수지 지면과 기지에도 같은 방식으로 보정한다. 현재 배경만 GPU에 보관한다. 원본에 없는 세부 묘사를 복원하지는 않는다.
