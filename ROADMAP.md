# Roadmap

라이브 모바일 게임 채용 시장에서 실제로 요구되는 심화 주제를 수요 순서대로 라이브러리에 적용합니다.
(2026-07 게임잡 Unity 클라이언트 공고 분석 기준 — 최적화·Addressables·빌드/SDK 순)

**원칙: 측정 → 개선 → 검증 단위로 커밋한다. 수치 없는 최적화 커밋은 하지 않는다.**

## Phase 1 — 프로파일링 기반 성능·메모리 최적화

- [ ] 기준 측정: 데모 씬 몬스터 대량 스폰 시나리오를 Unity Profiler / Memory Profiler로 캡처
- [ ] GC 할당 제거: 문자열 연결·박싱·클로저 캡처 지점 추적, 게임플레이 루프 프레임당 0B 목표
- [ ] Frame Debugger로 드로우콜 분석 → 스프라이트 아틀라스 적용, 배칭·SRP Batcher 호환 확인
- [ ] UI 최적화: Canvas 리빌드 최소화, Layout 그룹 정리, RectMask2D 활용
- [ ] 텍스처 메모리: ASTC 압축 포맷 정리 및 플랫폼별 세팅
- [ ] 결과 문서화: `docs/optimization-report.md`에 전/후 수치 기록

## Phase 2 — Addressables 마이그레이션

- [ ] Resources 로드(DataTable·프리팹·오디오)를 Addressables로 전환
- [ ] 그룹/라벨 설계, 의존성 분석 및 메모리 해제 정책 (`Release` 시점 명시)
- [ ] TextureCache를 Addressables 핸들 기반 LRU로 재구성
- [ ] 원격 카탈로그 구성으로 라이브 패치 흐름 시뮬레이션

## Phase 3 — 빌드 파이프라인 · 네이티브/SDK 연동

- [ ] 커맨드라인 빌드 스크립트 (Android AAB / iOS Xcode 프로젝트)
- [ ] GitHub Actions(또는 Jenkins)로 빌드 자동화 — 커밋 시 APK 산출
- [ ] Firebase 연동: 푸시 알림(FCM) + Analytics — 알림 권한 요청 흐름 포함
- [ ] IL2CPP 빌드 크래시 심볼리케이트 절차 문서화

## Phase 4 — 렌더링 심화 (선택)

- [ ] SRP Batcher 호환 HLSL 셰이더 1종 작성
- [ ] `ScriptableRendererFeature` 기반 커스텀 렌더 패스 (아웃라인 또는 디졸브)
