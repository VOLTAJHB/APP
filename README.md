# Hello World WinForms Application

.NET 8.0 WinForms 프레임워크를 사용한 간단한 Hello World 메시지박스 프로그램입니다.

## 프로젝트 설명

이 프로그램은 실행 시 "Hello World" 메시지를 표시하는 메시지박스를 띄웁니다.

## 요구 사항

- .NET 8.0 SDK
- Windows 운영체제

## 프로젝트 구조

- `HelloWorldWinForms.csproj`: 프로젝트 설정 파일
- `Program.cs`: 프로그램 진입점
- `Form1.cs`: 메인 폼 클래스 (메시지박스 표시 로직 포함)
- `Form1.Designer.cs`: 폼 디자이너 생성 코드

## 빌드 및 실행 방법

### 빌드

```bash
dotnet build
```

### 실행

```bash
dotnet run
```

또는 Visual Studio에서 솔루션을 열고 F5를 눌러 실행할 수 있습니다.

## 기능

프로그램이 시작되면 자동으로 다음과 같은 메시지박스가 표시됩니다:
- 제목: "Greeting"
- 내용: "Hello World"
- 아이콘: Information
- 버튼: OK

## 코드 설명

메시지박스는 `Form1.cs`의 `Form1_Load` 이벤트 핸들러에서 표시됩니다:

```csharp
private void Form1_Load(object? sender, EventArgs e)
{
    MessageBox.Show("Hello World", "Greeting", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
```
