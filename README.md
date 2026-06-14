# 실시간 재고관리 프로그램

## 개발 환경
- Visual Studio 2022
- C# Windows Forms
- .NET 8.0
- SQLite
- NuGet 패키지: Microsoft.Data.Sqlite

## 실행 방법
1. `RealtimeInventoryManager.sln` 파일을 Visual Studio 2022로 엽니다.
2. 상단 메뉴에서 `빌드 > 솔루션 빌드`를 실행합니다.
3. `시작` 버튼을 눌러 실행합니다.
4. 최초 실행 시 `inventory.db` 파일이 자동 생성됩니다.

## 로그인 계정
- 관리자: admin / 1234
- 일반 사용자: user / 1234

## 포함 기능
- 로그인
- 품목 등록 / 수정 / 삭제
- 입고 처리 / 출고 처리
- 재고 조회 / 검색 / 정렬
- 부족 알림 확인
- 입출고 이력 확인
- SQLite DB 자동 생성

## DB Browser에서 DB 확인 방법
실행 후 아래 경로에 DB 파일이 생성됩니다.

`bin\Debug\net8.0-windows\inventory.db`

DB Browser for SQLite에서 해당 파일을 열면 Items, Transactions, Users, Notifications 테이블을 확인할 수 있습니다.

## 발표 시연 순서 추천
1. admin / 1234로 로그인
2. 품목 등록
3. 입고 처리
4. 출고 처리
5. 현재 재고보다 많은 수량 출고 시도
6. 부족 알림 확인
7. 입출고 이력 확인
8. DB Browser에서 inventory.db 확인
