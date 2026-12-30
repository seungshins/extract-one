# 036 · 저수지 전장과 총기 역할

## 플레이 규칙
0.14.1부터 [기존 초안](15-reservoir.md)의 고정 화면을 캐릭터 중심 추적으로 바꾼다. 복도뷰의 수평 배경은 유지한다. 저수지에서는 외곽 숲, 지면, 건물, 인물을 따로 그린다. 건물 바닥 영역은 이동과 시야, 피탄 판정에 공유한다. 캐릭터가 지붕에 가리면 건물만 반투명해진다.

## 림월드 조사와 적용
[거리별 명중률](https://rimworldwiki.com/wiki/Weapons), [사냥과 장거리 단발](https://rimworldwiki.com/wiki/Bolt-action_rifle), [중거리 범용 소총](https://rimworldwiki.com/wiki/Assault_rifle), [근접 저지력](https://rimworldwiki.com/wiki/Pump_shotgun)을 참고했다. [차지 라이플](https://rimworldwiki.com/wiki/Charge_rifle)은 펄스 충전식 점사이고 [빔 리피터](https://rimworldwiki.com/wiki/Beam_repeater)는 Odyssey DLC의 장시간 연사 무기다. 아래 수치는 이 게임의 화면 단위 및 초 기준 독자 조정값이다.

|종류|위력|간격|거리|기동|용도|
|---|---:|---:|---:|---:|---|
|경비 카빈|48|0.43|820|100%|진입 보급과 안정적인 2발 교전|
|돌격소총|30|0.19|660|95%|이동하며 사격 지속|
|순찰 권총|26|0.265|328|121%|2칸 휴대, 건물 모서리 우회|
|사냥 소총|97|1.09|980|85%|정지 조준 시 일반 경비 한 발 제압, 빗나가면 긴 빈틈|
|레이저 소총|17|0.108|540|92%|상층 광학병기대, 낮은 반동과 짧은 연속 펄스|

총기 ID 67~201. 앞의 두 총기는 기존 번호 그대로 유지한다. 창고에서 1개만 분리해 편집하며 교체한 파츠는 창고로 돌려준다. 차후 산탄총은 엄폐를 고려한 산탄 판정, 기관단총은 좁은 구역의 근접 기동, 중기관총은 사격 중 감속을 실험한다. 초기 카빈과 사냥 소총의 사거리가 화면보다 길어 장거리 이점은 추가 검증한다.

## 출처
사진 4종의 출처와 사용 조건은 [배포 고지문](../../Notices/Credits.txt)에 있다. [OpenVFX Heavy muzzle flash](https://openvfx.ai/assets/16-frame-continuous-energy-beams-orbital-lasers/#w27-vblp-heavy-muzzle-flash-f01-charge-1) 16프레임은 CC0. MotionKit의 openassets.py로 검색, 다운로드, SHA256 확인 후 Flare1_0~15로 사용했다. 스프라이트는 게임 렌더링 단계에서 색감과 방향을 조정했다.

## OpenAI image_gen 배경 및 UI 생성 기록
### FieldMetal
Transparent square sprite atlas for wilderness survival RPG UI. Four rows equal height, evenly spaced. First row a very wide thin dark forest green leather empty banner with antique brass edge trim and rivets, second row a wide smoked black iron empty nameplate flanked by worn brass wings, third row four separate circular detailed enamel military pins: red heart, turquoise lightning, golden compass, silver bullet. Bottom row four square recessed black empty slots in worn brass, teal, silver, amber. No text or numbers. Realistic detailed painterly.

### Canopy
Wide landscape 16:9 full bleed video game environment, uninterrupted dense lush evergreen forest canopy seen from a very high near overhead drone angle, late afternoon warm highlights from upper left, mossy dark cool green fir trees, painterly detailed realistic pixel RPG texture. 35 small trees across width. No horizon, sky, paths, clearings, UI, buildings or characters. Subtle shadowy forest floor in gaps.

### PumpHouses
Transparent square sprite atlas EXACTLY 2 by 2 grid, four separate isolated derelict industrial buildings for a detailed painterly realistic survival game at an overgrown hydroelectric dam. Elevated 3/4 overhead orthographic RPG camera looking steeply DOWN at 55 degrees, showing broad roofs AND front walls, tiny amount of right side visible, rectangular footprints aligned screen horizontally not diamond, compact wide buildings. Sun upper left. Top left mossy rusty red corrugated roof pump house with exposed brass pipes and green rolling doors, top right concrete security office with blue metal roof and window shutters, bottom left old transformer garage with yellow vents, bottom right derelict long military warehouse with green roof and closed doors. Equal sized objects fill their quadrants with clean transparent gutters all around. NO ground slabs, no trees, no text, no icons, no characters, no cast shadows. Detailed handpainted pixel art, weathered textures, muted earth colors.
