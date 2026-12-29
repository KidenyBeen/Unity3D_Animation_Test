# 3D 슈팅 | 지형과 날씨

기존 전투 씬을 유지하면서 설산, 사막, 평지, 숲과 돌산을 탐험하는 야외 씬을 추가했습니다. 지형을 직접 만들고 캐릭터가 서 있는 지역과 높이에 맞춰 강수 효과를 전환하는 것이 목표였습니다.

## 실행과 조작

- Unity Hub에서 **Unity 2022.3.33f1**로 열고 [Main](Assets/Scenes/Main.unity)을 재생합니다. Esc로 메뉴를 열고 [TerrainScene](Assets/Scenes/TerrainScene.unity)을 선택해 야외 지형으로 이동합니다.
- WASD로 이동하고 왼쪽 Shift로 달립니다. 마우스 오른쪽 버튼으로 조준하고 왼쪽 버튼으로 사격합니다.

## 학습 목표와 구현

- **씬 전환** — [SceneControl](Assets/Scripts/UIScripts/SceneControl.cs)에서 현재 씬 이름을 확인해 같은 씬을 다시 불러오지 않도록 했습니다.
- **지형 제작** — 중앙 설산을 기준으로 주변을 네 구역으로 나눴습니다. [Terrain](Assets/Terrain)의 높이와 바닥 텍스처를 조절하고 Tree Editor로 식생을 구성했습니다.
- **날씨 판정** — [WheatherControl](Assets/Scripts/WheatherControl.cs)이 아래로 최대 20단위까지 Raycast를 쏴 지형 태그를 확인합니다. 숲·산·평지에서는 캐릭터의 Y 좌표가 158 이상이면 눈, 그보다 낮으면 비를 내립니다. 사막에서는 두 효과를 모두 멈춥니다.

[3D 지형과 날씨 애니메이션 시연 영상 보기 (YouTube)](https://youtu.be/UL2XsQE-v94)

## 트러블슈팅 | 달릴 때 강수 효과가 뒤처지는 문제

야외 맵 전체에 비와 눈을 뿌리면 처리 부담이 커질 수 있어 캐릭터 주변에서만 [파티클](Assets/Particle)을 재생했습니다. 생성 위치는 캐릭터보다 10단위 위에서 이동하도록 했습니다.

**미해결** — 걸을 때는 자연스럽지만 빠르게 달리면 눈과 비가 캐릭터 뒤에 남아 보입니다. 다음 실험에서는 같은 경로를 걷고 달리며 생성 범위와 입자 수명을 하나씩 바꿔 화면 앞쪽의 빈 영역을 비교할 계획입니다.

## 사용 에셋

- [3D Game Kit – Character Pack](Assets/3D%20Game%20Kit%20-%20Character%20Pack)에서 Ellen과 적 캐릭터를 활용했습니다.
- [Terrain Sample Assets](Assets/TerrainSampleAssets)와 [Mountain Terrain rocks and tree](Assets/Mountain%20Terrain%20rocks%20and%20tree)에서 지형 브러시, 텍스처, 바위와 수목 리소스를 활용했습니다.

## 제한사항

발걸음에 맞춰 흙이 튀는 효과와 동굴 지형은 구현하지 않았습니다. 강수 범위에 따른 프레임 성능 차이는 측정하지 않았습니다.
