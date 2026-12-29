# 3인칭 슈팅과 야외 지형 | Unity 게임엔진 2

권총으로 몰려오는 적을 상대하는 3인칭 슈팅 게임입니다. 과제 01에서 캐릭터 **Ellen**의 이동과 사격, 적의 추격과 공격을 구현했습니다. 과제 02에서는 기존 전투 씬을 유지하고, 같은 캐릭터로 숲과 설산을 오가며 날씨 변화를 경험하는 야외 씬을 추가했습니다.

## 학습 목표

| 단계 | 목표 | 확인할 장면 |
| --- | --- | --- |
| 과제 01 · [Main](Assets/Scenes/Main.unity) | 이동 방향과 조준 방향을 따로 제어하고 적의 공격 시점을 애니메이션에 맞추기 | 옆으로 걸으며 사격하기, 공격 직전 사거리 벗어나기 |
| 과제 02 · [TerrainScene](Assets/Scenes/TerrainScene.unity) | 지역마다 다른 지형과 식생을 만들고 캐릭터의 위치에 맞춰 강수 효과 바꾸기 | 숲에서 설산으로 올라가며 비가 눈으로 바뀌는 과정 |

[▶ 3D 슈팅과 지형·날씨 시연 영상 보기 (YouTube)](https://youtu.be/UL2XsQE-v94)

## 실행과 조작

Unity Hub에서 저장소 루트를 **Unity 2022.3.33f1**로 열고 [Main](Assets/Scenes/Main.unity)을 재생합니다. Esc로 메뉴를 열어 야외 씬을 선택할 수 있습니다.

| 입력 | 동작 |
| --- | --- |
| WASD / 마우스 이동 | 카메라 기준 이동 / 시점 회전 |
| 왼쪽 Shift + 이동 | 총을 내린 상태에서 달리기 |
| 마우스 오른쪽 버튼 유지 / 왼쪽 클릭 | 권총 조준 / 조준 중 발사 |
| Esc / F10 | 메뉴 열기·닫기 / 테스트용 체력 100 회복 및 부활 |

## 과제 01 · 3인칭 캐릭터와 전투

### 움직이면서 조준하는 방법

Ellen과 애니메이션 클립의 리그를 Humanoid로 통일했습니다. 부모 Player는 Character Controller로 이동하고 [EllenTriggerCtr](Assets/Scripts/EllenTriggerCtr.cs)로 피격을 감지합니다. 자식 Ellen의 [EllenAnimationCtr](Assets/Scripts/EllenAnimationCtr.cs)는 입력과 Animator를 연결하고 [EllenStatus](Assets/Scripts/EllenStatus.cs)는 체력을 관리합니다.

- **방향 전환** — 전진 클립의 회전 오프셋을 바꿔 여러 방향의 동작을 만들었습니다. 걷기·달리기·조준 보행에는 2D Freeform Directional Blend Tree를, 피격에는 맞은 방향에 가까운 동작을 고르는 2D Simple Directional을 사용했습니다.
- **이동 사격** — 움직이면서 조준하면 Avatar Mask로 상체만 제어하는 레이어의 가중치를 1로 올립니다. 하체는 걷기를 이어 가고 상체는 총을 겨눕니다. 오른손 뼈에 연결한 권총은 장착·수납 애니메이션 이벤트에 맞춰 켜고 끕니다.
- **시점과 탄환** — [CameraMove](Assets/Scripts/CameraMove.cs)는 캐릭터 뒤쪽의 오프셋을 유지합니다. 카메라 전방 20단위 안의 충돌 지점으로 상체가 향하며, 충돌이 없으면 전방 20단위 지점을 봅니다. 실제 탄환은 [GunSettings](Assets/Scripts/GunSettings.cs)가 발사 이벤트에 맞춰 총구에서 생성하고 3초 후 제거합니다.

### 적의 추격과 공격

[EnemySpawnCtr](Assets/Scripts/EnemySpawnCtr.cs)는 5초마다 빈 생성 지점 중 하나를 무작위로 선택해 일반 적을 배치합니다. 일반 적 처치 수가 10에 도달하면 정예 적을 생성하고 카운트를 초기화합니다.

[Chomper](Assets/Scripts/ChomperAnimationCtr.cs)는 수평 거리가 20단위 미만이면 NavMeshAgent로 플레이어를 추격하고, 탐지 범위를 벗어나면 생성 위치로 돌아갑니다. 공격 거리에서는 1초를 기다린 뒤 공격합니다. 피격 시에는 네 가지 반응 중 하나를 무작위로 재생합니다.

## 과제 02 · 야외 지형과 파티클

[씬 선택 메뉴](Assets/Scripts/UIScripts/UIMenuControl.cs)에서 기존 전투 공간과 야외 지형을 오갈 수 있습니다. 메뉴가 열리면 게임 시간을 멈춥니다. UIMenuControl은 현재 씬과 선택한 씬이 다를 때만 새 씬을 불러오고, 같은 씬이면 메뉴를 닫고 게임을 재개합니다.

- **맵 경계** — 500 × 500 크기의 [Terrain](Assets/Terrain) 네 개를 붙여 1,000 × 1,000의 플레이 영역을 만들었습니다. 이동은 투명 벽으로 제한하고 외곽에 지형 12개를 더 배치해 경계에서도 풍경이 이어지도록 했습니다.
- **지역 구성** — 중앙 설산 주변을 사막·평지·숲·돌산으로 나눴습니다. 각 구역은 설산용 공통 텍스처를 포함해 최대 네 개의 Terrain Layer를 사용합니다. Tree Editor로 만든 나무는 줄기에만 충돌체를 붙이고 숲에 대량 배치한 뒤 산 위에 놓인 나무를 지웠습니다.
- **날씨 판정** — [WheatherControl](Assets/Scripts/WheatherControl.cs)이 아래로 최대 20단위까지 Terrain 레이어를 검사합니다. 숲·산·평지에서는 플레이어의 월드 Y 좌표가 158 이상이면 눈, 그 아래면 비가 내립니다. 사막에서는 두 효과를 모두 정지합니다.
- **전투와 환경 효과** — [파티클](Assets/Particle) 다섯 종류 중 Shoot는 발사 이벤트, Blood는 적의 피격에 연결했습니다. Cloud는 설산 위에서 반복 재생하고 rain과 snow는 캐릭터 위 10단위에서 이동합니다.

## 트러블슈팅

### 이동을 시작할 때 이미 든 총을 다시 꺼내는 문제

정지 사격과 이동 사격을 서로 다른 레이어에서 처리하면서 상태가 바뀔 때 장착 동작이 반복됐습니다. 장착 여부를 나타내는 `GunSetOn`을 전이 조건에 추가해 이미 권총을 들었다면 바로 조준 자세로 이어지게 했습니다.

### 위아래를 조준할 때 몸 전체가 기울어지는 문제

카메라 회전을 캐릭터에 그대로 적용하면 발과 몸통까지 기울었습니다. 캐릭터에는 Y축 회전만 적용하고 카메라 회전을 별도로 계산했습니다. 몸통을 직접 회전시키던 처리는 `OnAnimatorIK`에서 `SetLookAtWeight`와 `SetLookAtPosition`으로 조준 지점을 바라보도록 바꿨습니다.

### 공격 범위에 다시 들어가자마자 맞는 문제

플레이어가 물러나도 이전 공격의 대기 코루틴이 계속 실행될 수 있었습니다. Chomper가 공격 거리에서 벗어나면 `StopCoroutine`으로 대기를 취소하고 공격 상태를 초기화해 재진입 시 다시 1초를 기다리게 했습니다.

### 빠르게 달리면 비와 눈이 뒤처지는 문제 (미해결)

맵 전체에 입자를 생성하는 부담을 줄이기 위해 캐릭터 주변에만 강수 효과를 재생했습니다. 걸을 때는 자연스럽지만 달리면 입자가 뒤에 남아 보입니다. 다음에는 같은 이동 경로에서 생성 범위와 입자 수명을 각각 바꿔 화면 앞쪽의 빈 영역을 비교할 계획입니다.

## 사용 에셋과 제한사항

- [3D Game Kit – Character Pack](Assets/3D%20Game%20Kit%20-%20Character%20Pack)의 Ellen, Chomper, Grenadier와 애니메이션을 활용했습니다.
- [Terrain Sample Assets](Assets/TerrainSampleAssets)와 [Mountain Terrain rocks and tree](Assets/Mountain%20Terrain%20rocks%20and%20tree)의 지형 브러시, 텍스처, 바위와 수목을 활용했습니다.
- 이동 사격 중 총구가 크게 흔들리는 부분은 개선이 필요합니다. 장애물을 넘는 파쿠르, 발걸음에 맞춘 흙먼지와 동굴 지형은 구현하지 않았습니다. 강수 범위에 따른 프레임 성능 차이는 측정하지 않았습니다.
