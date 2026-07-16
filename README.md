# Unity Core Library

유니티 게임을 만들며 반복적으로 마주친 문제들을, 재사용 가능한 형태로 풀어 정리한 개인 라이브러리입니다.

출시 프로젝트에서 검증했던 패턴들을 특정 게임에 종속되지 않게 처음부터 다시 구현했고,
그 과정에서 콜백·코루틴 중심이던 기존 구조를 **UniTask 기반 비동기 구조**로 재설계했습니다.
각 모듈이 실제로 동작하는 모습을 보여주기 위해 Title → Lobby → InGame 흐름의 미니 방치형 게임 데모를 함께 구성했습니다.

> 진행 중인 심화 작업(프로파일링 기반 최적화, Addressables 마이그레이션, URP 커스텀 렌더 패스)은 [ROADMAP.md](ROADMAP.md) 참고.

## 왜 UniTask인가

코루틴 대신 UniTask를 선택한 이유:

- **힙 할당 제거** — 코루틴은 `IEnumerator`·`YieldInstruction`에서 매번 할당이 발생하지만, UniTask는 struct 기반이라 async 흐름에서 GC 부담이 없음
- **PlayerLoop 직접 통합** — MonoBehaviour 생명주기에 묶이지 않아, POCO 레벨에서도 비동기 로직 구성 가능
- **구조적 취소** — `CancellationToken`이 async 체인 전체에 전파되어, 화면 전환·상태 전환 시 진행 중인 동작을 누수 없이 정리

## 문제 → 설계

### 상태 전환 중 비동기 동작이 살아남는 문제 → PlayerStateMachine

상태 전환 시 이전 상태의 연출·이동이 아직 실행 중이면 레이스 컨디션과 시각적 깨짐이 발생합니다.
상태별 `CancellationTokenSource`를 외부 토큰과 연결(Linked)해서, **전환 순간 이전 상태의 모든 비동기
동작이 체인째 취소**되도록 설계했습니다. 전투(`CombatModule`)·이동(`MovementModule`)은 모듈로 분리해
상태 로직과 행동 구현을 나눴습니다.

### 대량 스폰의 GC 스파이크 → ObjectPool\<T\>

몬스터를 `Instantiate`/`Destroy`로 반복 생성하면 스폰 웨이브마다 GC 스파이크가 생겨 프레임이 출렁입니다.
Prewarm + 재사용으로 런타임 할당을 제거했고, `IPoolable`(`OnReused`/`OnReturned`) 훅으로
재사용 시점의 상태 초기화를 강제해 "풀에서 나온 오브젝트가 이전 상태를 들고 있는" 고전적인 버그를 차단했습니다.
Active/Inactive 컬렉션을 노출해 런타임 풀 상태를 추적할 수 있습니다.

### 시스템 간 강결합과 협업 병목 → EventChannel

UI·게임플레이 이벤트 연결이 코드에 박혀 있으면 시스템끼리 직접 참조가 늘고,
연결 하나 바꿀 때마다 프로그래머를 거쳐야 합니다. 이벤트 채널을 `ScriptableObject` 에셋으로 분리해
**참조 방향을 역전**시켰고, 기획자·디자이너가 인스펙터에서 직접 연결/제외할 수 있게 했습니다.

- `EventChannel<T>` 제네릭 — 값 타입부터 구조체·함수 전달까지 지원
- `InvokeAsync` — UniTask 기반 비동기 브로드캐스트, `CancellationToken` 전파
- 리스너 예외 격리 — 한 리스너의 예외가 나머지 리스너 실행을 막지 않음

### 밸런스 수정마다 코드 배포 → 데이터 주도 설계

챕터·아이템·업그레이드 수치를 CSV 테이블로, 몬스터·플레이어 스탯을 ScriptableObject
(`MonsterDefinition`, `PlayerStats`)로 분리해 코드 수정 없이 데이터만으로 밸런스를 조정합니다.

### 텍스처 중복 로드 → TextureCache

동일 텍스처의 중복 로드를 막는 LRU 캐시. 상한 초과 시 가장 오래 사용되지 않은 항목부터 해제합니다.
(Addressables 핸들 기반 재구성 예정 — ROADMAP Phase 2)

## 데모 게임 흐름

```
0.Title  →  1.Lobby  →  2.InGame
                         ├─ MonsterSpawner (ObjectPool 기반 스폰)
                         ├─ GoldGenerator  (재화 생성)
                         └─ UpgradeManager (CSV 테이블 기반 업그레이드)
```

## 환경

- Unity 2022.3.41f1 (LTS)
- [UniTask](https://github.com/Cysharp/UniTask)
- NHN Gamebase Package Manager (GPM)
