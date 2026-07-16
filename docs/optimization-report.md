# 최적화 리포트 (Phase 1)

원칙: 측정 없이 고치지 않는다. 모든 개선은 전/후 수치를 남긴다.

## 측정 시나리오

- 씬: InGame 데모, `StressTestRunner`로 몬스터 200마리 유지 (spawnPerSecond 20)
- 5분 유지, Unity Profiler(CPU/Memory) 캡처. GC 측정 시 `showOverlay` 끄기
- 캡처 환경: 에디터 기준 1차 → Development Build(Android 실기기) 2차
- 확인 지표: 평균 프레임 타임(ms), GC Alloc/frame(B), Gen0 Collect 횟수/분, SetPass/Batches(Frame Debugger), 힙 크기(MB)

## Baseline (측정 후 기입)

| 지표 | 에디터 | 실기기 | 비고 |
|---|---|---|---|
| 평균 프레임 타임 (ms) | | | |
| GC Alloc / frame (B) | | | |
| Gen0 Collect / 분 | | | |
| SetPass Calls / Batches | | | |
| 힙 크기 (MB) | | | |

## 코드 리뷰 기반 의심 지점 (측정으로 검증할 것)

1. **재화 UI 갱신 경로의 문자열 할당** — `GoldGenerator.Update` → `UIManager.RefreshGoodsUI` → `GoodsUI.SetValues`
   - `Gold.ToString("N0")` + `Gem.ToString("N0")`가 골드 적립 틱마다 실행 (배율 상승 시 매 프레임)
   - 값이 안 변한 젬 텍스트까지 매번 재할당, `GetUserData<T>` 반복 조회
   - 개선 후보: 값 변경 시에만 갱신(dirty 체크), 젬/골드 분리, 캐시된 참조 사용
2. **`MonsterSpawner.TryGetNearest`의 인터페이스 경유 열거** — `ObjectPool<T>.Active`가 `IReadOnlyCollection<T>`로 노출되어 foreach 시 열거자 박싱 할당 발생 가능
   - 개선 후보: 풀 내부에 비할당 순회 API 추가(HashSet 직접 노출 또는 리스트 스냅샷) — 공격 검색 빈도만큼 발생하므로 측정 우선순위 높음
3. **`Logger`의 `DateTime.Now.ToString(...)` 할당** — DEV_VER 제외 빌드에서도 `LogError` 경로는 잔존. 에러 빈발 구간에서 확인
4. **`Monster.FixedUpdate`** — 몬스터 수 × FixedUpdate 빈도의 프로퍼티 접근·정규화 비용 (할당은 없음, CPU 시간만 확인)
5. **`UIManager.FadeCo`** — 호출마다 `new WaitForSeconds` (빈도 낮음, 저우선)

## 개선 기록

| 날짜 | 대상 | 전 | 후 | 커밋 |
|---|---|---|---|---|
| | | | | |
