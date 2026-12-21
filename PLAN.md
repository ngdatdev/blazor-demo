# Kế hoạch học Blazor WebAssembly: BookStore (Client-side)

- Bắt đầu: 18/12/2026
- Phạm vi giai đoạn 1: website chạy 100% ở client (Blazor WebAssembly standalone), chưa có backend hay DB. Riêng Step 8 gọi một public API.
- Giai đoạn 2 (sau khi được review): CRUD theo Clean Architecture.

Cách làm: tự code từng step, xong thì tự review theo checklist, sửa, commit rồi mới qua step tiếp.

---

## Bảng theo dõi tiến độ

| Step | Nội dung | Trạng thái | Ngày xong | Commit |
|---|---|---|---|---|
| 0 | Setup môi trường & project | ✅ Xong | 20/12/2026 | c1c0afc |
| 1 | Build page | ✅ Xong | 20/12/2026 | 09260ec |
| 2 | Build component & tái sử dụng | ✅ Xong | 20/12/2026 | 7afb4da |
| 3 | Quản lý State ⭐ | ✅ Xong | 20/12/2026 | 114291b |
| 4 | Blazor Lifecycle ⭐ | ✅ Xong | 21/12/2026 | (xem git log) |
| 5 | Xử lý action (button, form) & điều hướng | ⬜ Chưa làm | | |
| 6 | Gọi JavaScript từ .NET | ⬜ Chưa làm | | |
| 7 | Gọi .NET (Blazor) từ JavaScript | ⬜ Chưa làm | | |
| 8 | Gọi public API từ client | ⬜ Chưa làm | | |
| ✔ | Gửi review giai đoạn 1 | ⬜ | | |

Trạng thái: ⬜ Chưa làm · 🟡 Đang làm · 🔍 Chờ review · ✅ Xong

---

## Quy ước chung (áp dụng cho mọi step)

Chi tiết đầy đủ xem skill `blazor-conventions` (`.claude/skills/blazor-conventions/SKILL.md`). Tóm tắt:

### Cấu trúc thư mục

```text
BookStore.Client/
├── Models/            # Book, Category...
├── Pages/             # Component có @page (gắn với URL)
│   └── Books/         # Gom theo feature
├── Components/        # Component tái sử dụng, KHÔNG có @page
│   ├── Books/         # Riêng của feature: BookCard
│   └── Shared/        # Dùng chung: ConfirmDialog, LoadingSpinner
├── Services/          # Logic lấy/xử lý dữ liệu, gọi API
├── State/             # State container dùng chung
├── Layout/            # MainLayout, NavMenu
└── wwwroot/
    ├── js/            # File JS cho interop
    └── appsettings.json
```

### Naming

| Thứ | Quy tắc | Ví dụ |
|---|---|---|
| Component / Page | PascalCase (bắt buộc) | `BookCard.razor` |
| `[Parameter]` | public property, PascalCase | `public Book Book { get; set; } = default!;` |
| Field private | `_camelCase` | `_books` |
| Method async | hậu tố `Async` | `LoadBooksAsync()` |
| `EventCallback` parameter | `On<Event>` | `OnDeleteRequested` |
| Handler trong component | `Handle<Event>` | `HandleDeleteClick`, `HandleCartChanged` |
| C# event | `<Noun>Changed`, không tiền tố `On` | `Changed` |
| Interface | tiền tố `I` | `IBookService` |
| Namespace | file-scoped, khớp thư mục | `namespace BookStore.Client.Models;` |

### Style trong file `.razor`

- Markup chỉ lo hiển thị, logic để trong `@code` hoặc code-behind.
- Khi `@code` dài hơn khoảng 30–50 dòng, tách sang `Xxx.razor.cs` (`partial class`).
- CSS riêng của component viết trong `Xxx.razor.css` (CSS isolation).
- `@foreach` phải có `@key`.
- Route parameter phải có constraint: `{Id:int}`.
- Không để warning tồn đọng, nhất là warning nullable.
- Toàn bộ UI text (label, button, thông báo, dữ liệu mẫu) viết bằng tiếng Anh. Tiền tệ hiển thị USD (`en-US`).

### Git

- Mỗi step ít nhất 1 commit, message dạng: `Step N - <nội dung>`.
- Có thể chia commit nhỏ hơn trong một step, miễn là mỗi commit build được.

---

## Step 0: Setup môi trường & project

Mục tiêu: có project chạy được, convention được cấu hình từ đầu.

### Việc cần làm

- [ ] Dùng .NET 9 SDK đang có sẵn trên máy (9.0.321). Mọi kiến thức trong plan đều chạy được trên .NET 9.
  - Khi IT cài xong .NET 10: đổi `<TargetFramework>net9.0</TargetFramework>` thành `net10.0` trong `.csproj`, nâng các package `Microsoft.AspNetCore.Components.*` lên bản 10.x, rồi build lại.
- [ ] Chọn IDE: Visual Studio 2022 17.14+/2026, Rider, hoặc VS Code + C# Dev Kit.
- [ ] Tại thư mục gốc repo (`D:\application\blazor`):
  - [ ] `dotnet new gitignore`
  - [ ] `dotnet new editorconfig`
  - [ ] `git init`
  - [ ] `dotnet new blazorwasm -o BookStore.Client`
  - [ ] (Khuyến khích) `dotnet new sln -n BookStore` rồi `dotnet sln add BookStore.Client`, để giai đoạn 2 thêm project dễ hơn.
- [ ] Mở `.csproj`, kiểm tra/thêm `Nullable=enable`, `ImplicitUsings=enable`, cân nhắc `TreatWarningsAsErrors=true`.
- [ ] Chạy `dotnet watch` trong thư mục project, mở trình duyệt xem app mẫu.

### Đọc hiểu (quan trọng)

- [ ] `Program.cs`: `WebAssemblyHostBuilder`, `RootComponents`, chỗ đăng ký DI (`builder.Services`).
- [ ] `App.razor`: `Router`, `Found` / `NotFound`, `RouteView`, `DefaultLayout`.
- [ ] `wwwroot/index.html`: Blazor được nạp vào trang như thế nào (`blazor.webassembly.js`, `<div id="app">`).
- [ ] `_Imports.razor`
- [ ] `Pages/Counter.razor`: event, state, re-render trong một file.
- [ ] Mở DevTools > Network, xem trình duyệt tải những gì (file `.wasm`, `.dll`). Đây chính là nghĩa của "chạy ở client".

### Tự kiểm tra

- Blazor WebAssembly khác Blazor Server và Blazor Web App (render mode Interactive WebAssembly) ở điểm nào?
- Vì sao không được để secret (API key...) trong project WASM?

### Hoàn thành khi

- App mẫu chạy được và đã commit `Step 0 - setup project`.

---

## Step 1: Build page

Mục tiêu: hiểu routing, page, route parameter.

### Kiến thức

- Directive `@page`, route template, route constraint (`{Id:int}`).
- `[Parameter]` nhận giá trị từ route.
- `NavLink` (khác `<a>` ở chỗ có class `active`).
- `<PageTitle>`.

### Việc cần làm

- [ ] `Models/Book.cs`: `record` gồm `Id`, `Title`, `Author`, `Price` (`decimal`), `Category`, `CoverUrl` (nullable).
- [ ] `Pages/Books/BookList.razor`: `@page "/books"`, hiển thị danh sách sách hardcode (khoảng 5–10 cuốn) dạng bảng hoặc lưới.
- [ ] `Pages/Books/BookDetail.razor`: `@page "/books/{Id:int}"`, hiện chi tiết; xử lý trường hợp không tìm thấy sách (hiện thông báo, không để crash).
- [ ] Trang Home đổi thành trang giới thiệu BookStore.
- [ ] Thêm trang 404 thân thiện (sửa phần `<NotFound>` trong `App.razor`).
- [ ] `NavMenu.razor`: thêm link "Books".
- [ ] Mỗi page đặt `<PageTitle>` phù hợp.
- [ ] Xóa `Counter`, `Weather` sau khi đã đọc hiểu.

### Best practice cần chú ý

- Page để trong `Pages/<Feature>/`.
- Format giá bằng format string (`ToString("C")` với culture `en-US`), không tự nối chuỗi `"$" + price`.
- Dùng `@key="book.Id"` trong `@foreach`.

### Tự kiểm tra

- Vào `/books/abc` thì chuyện gì xảy ra? Vì sao?
- Dữ liệu hardcode đang bị lặp ở 2 page. Nên để ở đâu? (gợi ý cho Step 3)

### Hoàn thành khi

- Điều hướng được qua lại giữa Home, Books, Detail; không có warning; commit `Step 1 - pages`.

---

## Step 2: Build component & tái sử dụng

Mục tiêu: tách UI thành component nhỏ, truyền dữ liệu vào và nhận sự kiện ra.

### Kiến thức

- `[Parameter]`, `[EditorRequired]`.
- `EventCallback` / `EventCallback<T>`: con báo sự kiện lên cha.
- `RenderFragment` / `ChildContent`: truyền markup vào component.
- `RenderFragment<T>`: component generic dạng template.
- `@typeparam`: generic component.
- CSS isolation (`.razor.css`).
- Code-behind (`.razor.cs`).

### Việc cần làm

- [ ] `Components/Books/BookCard.razor`: nhận `Book` và hiển thị dạng card. Dùng lại ở `BookList` và ở mục "Related books" trong `BookDetail`.
- [ ] `Components/Shared/ConfirmDialog.razor`: dùng `ChildContent` + `EventCallback OnConfirm / OnCancel`.
- [ ] `Components/Shared/LoadingSpinner.razor`, `EmptyState.razor`, `ErrorMessage.razor`: component nhỏ, tái sử dụng nhiều nơi.
- [ ] (Nâng cao) `Components/Shared/DataGrid.razor` generic với `@typeparam TItem` và `RenderFragment<TItem> RowTemplate`.
- [ ] Ít nhất 1 component dùng code-behind và 1 component có CSS isolation.

### Best practice cần chú ý

- Component chỉ nhận dữ liệu qua parameter và báo sự kiện qua `EventCallback`. Không tự sửa giá trị parameter bên trong component.
- Parameter bắt buộc thì gắn `[EditorRequired]`.
- Dùng `EventCallback` chứ không dùng `Action`/`Func` (`EventCallback` tự re-render cha và xử lý async đúng cách).
- Component tái sử dụng không nên phụ thuộc vào service hay page cụ thể (càng "ngốc" càng dễ dùng lại).

### Tự kiểm tra

- Vì sao không nên gán lại giá trị `[Parameter]` bên trong component con?
- `EventCallback` khác `Action` thế nào?

### Hoàn thành khi

- `BookList` và `BookDetail` gọn hơn, phần lặp đã thành component; commit `Step 2 - components`.

---

## Step 3: Quản lý State ⭐ (rất quan trọng)

Mục tiêu: hiểu state sống ở đâu, chia sẻ state giữa các component ra sao, khi nào UI re-render.

### Kiến thức

1. State cục bộ của component: field trong `@code`.
2. Truyền qua parameter: cha xuống con, con báo lên bằng `EventCallback`.
3. Cascading value: `<CascadingValue>` + `[CascadingParameter]`, hoặc `AddCascadingValue` trong `Program.cs`.
4. State container service (DI): một class giữ state, có `event Action? Changed`; component subscribe rồi gọi `StateHasChanged`.
5. DI lifetime trong WASM: `Singleton` và `Scoped` gần như giống nhau (chỉ có 1 user và 1 scope). Vẫn nên dùng `Scoped` để code chuyển sang Blazor Server/Web App vẫn đúng.
6. `StateHasChanged()`: khi nào Blazor tự gọi, khi nào phải gọi tay.
7. Persist state: state mất khi F5, lưu bằng `localStorage` (làm ở Step 6).
8. Biết thêm: các thư viện như Fluxor (theo mô hình Redux). Chưa cần dùng, chỉ cần biết là có.

### Việc cần làm

- [ ] `Services/BookService.cs` + `IBookService`: chuyển dữ liệu hardcode vào đây, đăng ký DI, inject vào page. Như vậy hết lặp dữ liệu từ Step 1.
- [ ] `State/CartState.cs`: giỏ hàng gồm danh sách item, `Add`, `Remove`, `Clear`, `TotalItems`, `TotalPrice`, `event Action? Changed`.
- [ ] Nút "Add to cart" ở `BookCard` / `BookDetail`.
- [ ] Badge số lượng giỏ hàng trên `NavMenu` hoặc header, tự cập nhật khi thêm sách.
- [ ] Trang `Pages/Cart/CartPage.razor` (`/cart`): danh sách item, đổi số lượng, xóa, tổng tiền.
- [ ] Theme sáng/tối bằng CascadingValue để so sánh với cách dùng service.

### Best practice cần chú ý

- Component subscribe `Changed` thì **phải implement `IDisposable` và unsubscribe**, nếu không sẽ bị memory leak.
- State container không để lộ `List<T>` cho bên ngoài sửa trực tiếp. Expose `IReadOnlyList<T>` và chỉ thay đổi qua method.
- Thay đổi state xong mới gọi `NotifyChanged()` một lần.
- Không lạm dụng cascading cho dữ liệu thay đổi liên tục (mỗi lần đổi, cả cây con bị re-render).

### Tự kiểm tra

- Khi nào dùng parameter, khi nào dùng cascading, khi nào dùng service?
- Quên unsubscribe thì chuyện gì xảy ra?
- Vì sao F5 thì giỏ hàng mất?

### Hoàn thành khi

- Giỏ hàng hoạt động, badge cập nhật real-time, không leak; commit `Step 3 - state management`.

---

## Step 4: Blazor Lifecycle ⭐ (rất quan trọng)

Mục tiêu: biết chính xác mỗi lifecycle method chạy khi nào và nên làm gì trong đó.

### Kiến thức (theo thứ tự chạy)

1. `SetParametersAsync`: hiếm khi override.
2. `OnInitialized` / `OnInitializedAsync`: chạy 1 lần khi component được tạo. Dùng để load dữ liệu ban đầu.
3. `OnParametersSet` / `OnParametersSetAsync`: chạy sau `OnInitialized` và mỗi lần parameter thay đổi.
4. `ShouldRender`: quyết định có render lại hay không.
5. `OnAfterRender(bool firstRender)` / `OnAfterRenderAsync`: chạy sau khi DOM đã cập nhật. Đây là chỗ an toàn duy nhất trong lifecycle để gọi JS (ngoài ra có thể gọi trong event handler).
6. `Dispose` / `DisposeAsync`: dọn dẹp (unsubscribe, hủy timer, dispose JS object).
7. `StateHasChanged`: kích hoạt render lại.

### Việc cần làm

- [x] Tạo `Pages/Lab/LifecycleDemo.razor`: override tất cả các method trên, mỗi method ghi log (`Console.WriteLine` hiện ở DevTools console) kèm thời gian.
- [x] Component con nhận parameter từ cha; bấm nút ở cha để đổi parameter, quan sát method nào chạy lại.
- [x] Bài học quan trọng: từ `/books/1` bấm sang sách liên quan `/books/2`. Cùng một component nên `OnInitialized` không chạy lại. Hãy sửa `BookDetail` để load dữ liệu trong `OnParametersSetAsync`.
- [x] Giả lập load chậm trong `OnInitializedAsync` (`await Task.Delay(1500)`), hiện `LoadingSpinner` trong lúc chờ. Quan sát lần render đầu khi dữ liệu còn `null`.
- [x] Dùng `ShouldRender` để chặn render thừa ở một component, quan sát log.
- [x] Dùng `System.Threading.Timer` hoặc `PeriodicTimer` cập nhật đồng hồ trên trang, dispose đúng cách.
- [x] Ghi lại sơ đồ thứ tự lifecycle (tự vẽ) vào mục ghi chú cuối file này.

### Best practice cần chú ý

- Luôn xử lý trạng thái "chưa có dữ liệu" (`null`) vì component render trước khi `OnInitializedAsync` hoàn tất.
- Không gọi JS trong `OnInitialized`. Chỉ gọi trong `OnAfterRenderAsync(firstRender)`.
- Không gọi `StateHasChanged` vô điều kiện trong `OnAfterRender`, sẽ gây vòng lặp render vô hạn.
- Có `CancellationTokenSource` thì hủy trong `Dispose`.

### Tự kiểm tra

- Vì sao `BookDetail` không cập nhật khi đổi `Id` nếu chỉ load trong `OnInitializedAsync`?
- `OnAfterRenderAsync` chạy mấy lần? `firstRender` để làm gì?

### Hoàn thành khi

- Giải thích được bằng lời toàn bộ lifecycle; bug của `BookDetail` đã sửa; commit `Step 4 - lifecycle`.

---

## Step 5: Xử lý action (button, form) & điều hướng

Mục tiêu: thành thạo event handling, data binding, form, và điều hướng bằng code.

### Kiến thức

- `@onclick`, `@oninput`, `@onchange`, `@onkeydown`; truyền tham số bằng lambda `@onclick="() => Remove(book.Id)"`.
- Handler sync và async (`Task`), tránh `async void`.
- `@onclick:preventDefault`, `@onclick:stopPropagation`.
- Data binding: `@bind`, `@bind:event="oninput"`, `@bind:after`, `@bind-Value` (two-way binding với component con).
- `EditForm`, `InputText`, `InputNumber`, `InputSelect`, `DataAnnotationsValidator`, `ValidationMessage`.
- `NavigationManager.NavigateTo(...)`, `NavLink`, query string với `[SupplyParameterFromQuery]`.
- `NavigationLock`: cảnh báo khi rời trang có form chưa lưu.

### Việc cần làm

- [ ] Ô tìm kiếm sách theo tên/tác giả, lọc ngay khi gõ (`@bind:event="oninput"`).
- [ ] Lọc theo category bằng dropdown, sắp xếp theo giá/tên.
- [ ] Đưa từ khóa tìm kiếm lên URL (`/books?q=harry&category=novel`) bằng `[SupplyParameterFromQuery]`, F5 vẫn giữ bộ lọc.
- [ ] Phân trang phía client (nút trước/sau).
- [ ] Trang `Pages/Checkout/CheckoutPage.razor`: `EditForm` gồm họ tên, email, SĐT, địa chỉ có validation; submit xong `NavigateTo("/order-success")` và xóa giỏ hàng.
- [ ] `NavigationLock` trên trang checkout khi form đã sửa mà chưa submit.
- [ ] Nút "Back" trên `BookDetail` dùng `NavigationManager`.

### Best practice cần chú ý

- Form model dùng `class` (có thể sửa) và tách riêng khỏi `Book` record: `CheckoutModel` có DataAnnotations.
- Logic xử lý nằm trong method, không viết lambda dài trong markup.
- Trong lúc submit thì disable nút để tránh double submit.
- Không dùng `NavigateTo(..., forceLoad: true)` nếu không thật sự cần (sẽ tải lại toàn bộ app).

### Tự kiểm tra

- `@bind` mặc định cập nhật lúc nào? Muốn cập nhật khi gõ thì làm sao?
- Vì sao đưa filter lên URL là trải nghiệm tốt hơn?

### Hoàn thành khi

- Tìm kiếm, lọc, checkout chạy trơn tru, validation đúng; commit `Step 5 - actions & navigation`.

---

## Step 6: Gọi JavaScript từ .NET

Mục tiêu: dùng JS khi Blazor không làm trực tiếp được (localStorage, focus, clipboard, thư viện JS bên ngoài).

### Kiến thức

- `IJSRuntime.InvokeVoidAsync` / `InvokeAsync<T>`.
- JS module isolation: `IJSObjectReference` với `import("./js/xxx.js")`, hoặc file collocated `Component.razor.js`.
- `ElementReference` (`@ref`): truyền element sang JS.
- Chỉ gọi JS sau khi đã render (`OnAfterRenderAsync`).
- Dispose `IJSObjectReference` (implement `IAsyncDisposable`).

### Việc cần làm

- [ ] `wwwroot/js/local-storage.js` (ES module): `getItem`, `setItem`, `removeItem` cho localStorage.
- [ ] `Services/LocalStorageService.cs`: bọc JS lại thành service C# (`GetAsync<T>`, `SetAsync<T>`, dùng `System.Text.Json`).
- [ ] Persist giỏ hàng: `CartState` lưu vào localStorage mỗi khi thay đổi, load lại khi app khởi động. F5 không còn mất giỏ (giải quyết câu hỏi ở Step 3).
- [ ] Tự động focus vào ô tìm kiếm khi vào trang Books (`ElementReference` + `focus()`).
- [ ] Nút "Copy link" trên `BookDetail` (clipboard API).
- [ ] Hộp `confirm()` của trình duyệt trước khi xóa khỏi giỏ, rồi so sánh với `ConfirmDialog` tự làm ở Step 2.
- [ ] (Tùy chọn) Tích hợp một thư viện JS nhỏ, ví dụ toast notification.

### Best practice cần chú ý

- Dùng JS module (`import`), không nhét function vào `window` hay vào `index.html`.
- Bọc JS interop trong service C# để component không biết gì về JS, trừ thao tác UI gắn với chính component (focus, scroll).
- Hạn chế số lần gọi JS (mỗi lần gọi có chi phí serialize). Không gọi trong vòng lặp lớn.
- Không thao tác DOM mà Blazor đang quản lý bằng JS, vì sẽ xung đột với render tree.

### Tự kiểm tra

- Vì sao không gọi JS được trong `OnInitializedAsync`?
- JS module isolation lợi hơn hàm global ở điểm nào?

### Hoàn thành khi

- Giỏ hàng giữ được sau F5; JS được bọc trong service; commit `Step 6 - .NET to JS interop`.

---

## Step 7: Gọi .NET (Blazor) từ JavaScript

Mục tiêu: JS gọi ngược vào C# (callback từ thư viện JS, sự kiện trình duyệt).

### Kiến thức

- `[JSInvokable]` trên method.
- Static method: `DotNet.invokeMethodAsync('BookStore.Client', 'MethodName', args)`.
- Instance method: `DotNetObjectReference.Create(this)` truyền sang JS, JS gọi `dotNetRef.invokeMethodAsync('MethodName', args)`.
- Phải `Dispose()` `DotNetObjectReference` để tránh leak.
- Biết thêm (chỉ có ở WASM): `[JSImport]` / `[JSExport]` (`System.Runtime.InteropServices.JavaScript`), nhanh hơn nhưng nâng cao.

### Việc cần làm

- [ ] Lắng nghe `window.resize`: JS gọi về C# để cập nhật kích thước màn hình, đổi layout (lưới hoặc danh sách) theo độ rộng.
- [ ] Nút "Back to top" chỉ hiện khi scroll quá 300px: JS bắt `scroll` rồi gọi instance method. Nhớ throttle/debounce ở phía JS.
- [ ] Phím tắt: nhấn `/` ở bất kỳ đâu thì focus ô tìm kiếm (JS bắt `keydown`, gọi C#).
- [ ] Một ví dụ dùng static `[JSInvokable]` (ví dụ JS lấy phiên bản app hoặc tổng tiền giỏ hàng).
- [ ] Gỡ event listener ở JS khi component dispose (export hàm `dispose` trong module).

### Best practice cần chú ý

- Ưu tiên instance method + `DotNetObjectReference` khi cần gắn với một component cụ thể.
- Luôn dispose cả 2 phía: `DotNetObjectReference` ở C#, `removeEventListener` ở JS.
- Throttle/debounce sự kiện tần suất cao (scroll, resize) ở JS trước khi gọi sang .NET.
- Method `[JSInvokable]` làm thay đổi UI phải gọi `StateHasChanged()`, vì Blazor không biết có thay đổi.

### Tự kiểm tra

- Vì sao cần `StateHasChanged()` trong method `[JSInvokable]`?
- Quên dispose `DotNetObjectReference` thì sao?

### Hoàn thành khi

- Các tương tác JS sang C# chạy đúng, không leak; commit `Step 7 - JS to .NET interop`.

---

## Step 8: Gọi public API từ client

Mục tiêu: thay dữ liệu hardcode bằng dữ liệu từ API thật, xử lý loading/lỗi.

### Chọn API

- Khuyến nghị: MockAPI.io. Tự tạo resource `books` với các field giống model, có đủ GET/POST/PUT/DELETE, dữ liệu được lưu thật và hỗ trợ CORS. Dùng tiếp được cho phần CRUD.
- Dự phòng: crudcrud.com (endpoint tạm thời); JSONPlaceholder/DummyJSON (dữ liệu không lưu, chỉ để demo GET).

### Kiến thức

- `HttpClient` được đăng ký sẵn trong `Program.cs` (xem template).
- `System.Net.Http.Json`: `GetFromJsonAsync<T>`, `PostAsJsonAsync`, `PutAsJsonAsync`, `DeleteAsync`, `ReadFromJsonAsync<T>`.
- Typed HttpClient với `AddHttpClient<IBookService, BookApiService>()` (cần package `Microsoft.Extensions.Http`).
- Cấu hình base URL trong `wwwroot/appsettings.json`.
- CORS: vì gọi từ trình duyệt nên API phải cho phép origin của app.
- Ba trạng thái UI: Loading, Error, Data (và Empty).
- `CancellationToken` để hủy request khi rời trang.

### Việc cần làm

- [ ] Tạo resource `books` trên MockAPI, seed khoảng 10–20 sách.
- [ ] `wwwroot/appsettings.json`: thêm `"BookApi": { "BaseUrl": "..." }`.
- [ ] `Services/BookApiService.cs` implement **cùng interface `IBookService`** đã có từ Step 3. Đổi DI từ service hardcode sang API mà không phải sửa page nào. Đây chính là lý do dùng interface.
- [ ] Đổi method trong `IBookService` sang async (`Task<IReadOnlyList<Book>>`...) nếu trước đó là sync.
- [ ] `BookList`, `BookDetail` hiển thị loading, lỗi (kèm nút "Retry") và trạng thái rỗng.
- [ ] Hủy request khi rời trang (`CancellationTokenSource` + `Dispose`).
- [ ] (Chuẩn bị cho CRUD) Thử gọi POST/PUT/DELETE một lần để chắc chắn API hoạt động; chưa cần làm UI.

### Best practice cần chú ý

- Component **không gọi `HttpClient` trực tiếp**, mà đi qua `IBookService`.
- Tách DTO (dữ liệu API trả về) khỏi model hiển thị nếu cấu trúc khác nhau.
- Không hardcode URL trong code; không để API key/secret trong WASM (người dùng tải được toàn bộ code về).
- Service để `HttpRequestException` đi lên; page bắt lỗi, hiện thông báo và nút "Retry". Không để exception làm crash cả trang.
- Cân nhắc thêm `<ErrorBoundary>` để bắt lỗi render không lường trước.

### Tự kiểm tra

- Vì sao đổi từ dữ liệu hardcode sang API mà page không phải sửa?
- Lỗi CORS là gì, tại sao gặp ở WASM mà gọi từ Postman thì không?

### Hoàn thành khi

- Toàn bộ dữ liệu sách lấy từ API; loading/lỗi được xử lý; commit `Step 8 - call public API`.

---

## Trước khi gửi review

- [ ] `dotnet build` không có warning.
- [ ] Đã xóa code thừa, code comment-out, `Console.WriteLine` debug (trừ trang `Lab`).
- [ ] Đã cập nhật bảng tiến độ ở đầu file.
- [ ] README ngắn: cách chạy, các tính năng, API đang dùng.
- [ ] Chuẩn bị giải thích được: State (Step 3) và Lifecycle (Step 4). Đây là 2 phần quan trọng nhất.
- [ ] Ghi các câu hỏi/khó khăn vào mục ghi chú bên dưới để hỏi trong buổi call.

---

## Giai đoạn 2: CRUD theo Clean Architecture (chờ hướng dẫn sau review)

Sẽ cập nhật sau buổi review. Các câu hỏi cần hỏi:

- [ ] Project dùng Blazor WASM standalone hay Blazor Web App (host ASP.NET Core)?
- [ ] Cấu trúc layer cụ thể của dự án (Domain / Application / Infrastructure / Presentation) và cách đặt tên project?
- [ ] Có dùng MediatR/CQRS, AutoMapper hay thư viện nào chuẩn của team không?
- [ ] Phía client có lib UI nào (MudBlazor, Radzen, Fluent UI...) hay tự viết?
- [ ] Team có `.editorconfig` hoặc coding convention riêng không?

---

## Ghi chú học tập

Mỗi step ghi lại: điều học được, lỗi gặp phải và cách sửa, câu hỏi còn thắc mắc.

### Step 0

-

### Step 1

-

### Step 2

-

### Step 3

-

### Step 4

- Sơ đồ lifecycle (rút ra từ log thật ở `/lab/lifecycle`):

```text
Lần đầu tạo component
  SetParametersAsync
    → OnInitialized
    → OnInitializedAsync ── await ──┐   (render lần 1 xảy ra NGAY khi gặp await, dữ liệu còn null)
                                    │   → OnAfterRender(firstRender = true)
    ← await xong ───────────────────┘
    → OnParametersSet{Async}
    → ShouldRender (bỏ qua ở lần render đầu)
    → render → OnAfterRender(firstRender = false)

Cha render lại với parameter mới
  SetParametersAsync → OnParametersSet{Async} → ShouldRender? → render → OnAfterRender(false)
  (OnInitialized KHÔNG chạy lại)

Component bị gỡ khỏi cây (@if false, rời trang)
  Dispose
```

- Quan sát từ log:
  - Cha `OnAfterRender` chạy trước con `OnAfterRender` ở lần đầu; con render lần 1 trước khi `OnInitializedAsync` xong.
  - "Re-render parent only": con có parameter toàn kiểu primitive không đổi thì Blazor bỏ qua con, không gọi `SetParametersAsync`.
  - `ShouldRender -> False`: `OnParametersSet` vẫn chạy (Value = 2) nhưng UI vẫn hiện giá trị cũ (1).
  - "Remove child" → `[Child] Dispose` chạy ngay.
- Bug `BookDetail`: `/books/1` → `/books/2` dùng lại cùng instance, chỉ `Id` đổi nên `OnInitializedAsync` không chạy lại. Sửa: load trong `OnParametersSetAsync`, guard `_loadedId == Id` để không load lại khi cha re-render, và kiểm tra `requestedId != Id` sau `await` để bỏ kết quả của request cũ.
- `LiveClock`: `PeriodicTimer` + `CancellationTokenSource`, hủy và dispose trong `Dispose`, nếu quên thì timer vẫn chạy sau khi component bị gỡ.
- Còn để sau: truyền `CancellationToken` vào `IBookService` (làm khi có HTTP thật ở Step 8).

### Step 5

-

### Step 6

-

### Step 7

-

### Step 8

-
