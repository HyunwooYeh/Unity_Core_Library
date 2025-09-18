# Unity Core Library

유니티 게임을 만들며 반복적으로 필요했던 코어 시스템들을 재사용 가능한 형태로 정리한 개인 라이브러리입니다.

출시 프로젝트에서 검증했던 패턴들을 특정 게임에 종속되지 않게 처음부터 다시 구현했고,
그 과정에서 콜백 중심이던 기존 구조를 **UniTask 기반 비동기 구조**로 개선했습니다.
각 모듈이 실제로 동작하는 모습을 보여주기 위해 Title → Lobby → InGame 흐름의 미니 방치형 게임 데모를 함께 구성했습니다.

## 핵심 모듈

| 모듈 | 위치 | 설명 |
|---|---|---|
| **EventChannel** | `Common/00.Lib/Events` | ScriptableObject 기반 이벤트 시스템 |
| **ObjectPool\<T\>** | `Common/00.Lib` | 제네릭 오브젝트 풀 |
| **PlayerStateMachine** | `2.InGame/Player/Module` | UniTask 기반 비동기 상태머신 |
| **DataTableManager / CSVReader** | `Common` | CSV 데이터 주도 설계 |
| **TextureCache** | `Common/00.Lib` | LRU 텍스처 캐시 |
| **AudioManager / SceneLoader / Logger / SingletonBehaviour** | `Common` | 공통 유틸리티 |

### EventChannel — ScriptableObject 이벤트 시스템

Event Bus·Observer 패턴을 대체하는 구조입니다. 채널이 에셋으로 존재하기 때문에
기획자·디자이너가 코드를 거치지 않고 인스펙터에서 이벤트를 연결할 수 있고, 시스템 간 결합도가 낮아집니다.

- `EventChannel<T>` 제네릭 설계 — 값 타입부터 구조체·함수 전달까지 지원
- `InvokeAsync` — UniTask 기반 비동기 브로드캐스트, `CancellationToken` 전파
- 리스너 예외가 다른 리스너의 실행을 막지 않도록 격리 처리

### PlayerStateMachine — 비동기 상태머신

상태 전환을 `async UniTask`로 처리하고, 상태별 `CancellationTokenSource`를 연결해
전환 시 진행 중이던 동작(연출·이동 등)이 안전하게 취소되도록 설계했습니다.
전투(`CombatModule`)·이동(`MovementModule`)을 모듈로 분리해 상태 로직과 행동 구현을 나눴습니다.

### ObjectPool\<T\>

- 생성 시 Prewarm, 부족 시 자동 확장
- `IPoolable` 인터페이스(`OnReused` / `OnReturned`)로 재사용 시점 훅 제공
- Active / Inactive 컬렉션 추적으로 디버깅 용이

### 데이터 주도 설계

밸런스 수치(챕터·아이템·업그레이드)를 CSV 테이블로 분리하고 `DataTableManager`가 로드합니다.
몬스터·플레이어 스탯은 ScriptableObject(`MonsterDefinition`, `PlayerStats`)로 정의해
코드 수정 없이 데이터만으로 조정할 수 있습니다.

## 데모 게임 흐름

```
0.Title  →  1.Lobby  →  2.InGame
                         ├─ MonsterSpawner (ObjectPool 기반 스폰)
                         ├─ GoldGenerator  (재화 생성)
                         └─ UpgradeManager (CSV 테이블 기반 업그레이드)
```

## 환경

- Unity 2022.3.41f1 (LTS)
- [UniTask](https://github.com/Cysharp/UniTask) — 비동기 처리
- NHN Gamebase Package Manager (GPM)
