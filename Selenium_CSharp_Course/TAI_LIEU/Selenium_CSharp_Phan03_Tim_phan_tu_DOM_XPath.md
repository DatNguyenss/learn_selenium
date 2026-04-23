.

## PHẦN 3 – TÌM PHẦN TỬ (DOM, LOCATOR, XPATH) – CỰC KỲ QUAN TRỌNG

Đây là phần **cốt lõi** của Selenium. Nếu bạn nắm vững phần này, 70% khó khăn trong automation sẽ biến mất.

---

### 1. Cách Selenium “nhìn” thấy website – DOM Tree

- Khi bạn mở một trang web, trình duyệt sẽ:
  - Nhận **HTML** từ server.
  - Phân tích và xây dựng một **cây DOM** (Document Object Model).
- **DOM Tree** là dạng cây phân cấp:

```text
html
 └── body
     ├── div
     │   └── input
     └── button
```

Mỗi **node** trong cây DOM tương ứng với **một element** (thẻ HTML) mà Selenium có thể tương tác:

- `input` → ô nhập liệu.
- `button` → nút bấm.
- `a` → link.
- `img` → hình ảnh.

👉 **WebDriver không “nhìn hình” như con người, mà thao tác trực tiếp trên DOM.**

---

### 2. Inspect Element – công cụ bắt buộc phải dùng

Trên Chrome:

- Chuột phải lên phần tử cần xem → `Inspect` (Kiểm tra).
- Hoặc bấm `F12` / `Ctrl + Shift + I`.

Bạn sẽ thấy:

- Panel chứa HTML (DOM).
- Khi di chuột trên từng dòng HTML:
  - Vùng tương ứng trên trang sẽ được **bôi màu**.

Đây là nơi bạn tìm:

- `id`, `name`, `class`, `placeholder`, `value`, `type`, v.v.
- Từ đó viết **locator** (By.Id, By.Name, CssSelector, XPath…).

---

### 3. iframe là gì? Tại sao Selenium “không thấy” element?

**iframe** là một trang web “con” được nhúng trong một trang web “cha”.

Ví dụ HTML:

```html
<iframe src="https://some-other-page.com" id="ad_iframe"></iframe>
```

Nếu một element nằm bên trong iframe:

- Selenium **không thể thao tác trực tiếp** nếu bạn đang ở context của trang cha.
- Bạn phải:
  1. **Switch vào iframe**.
  2. Tìm element bên trong.

Ví dụ C#:

```csharp
// Ví dụ: iframe có id="ad_iframe"
var iframeElement = driver.FindElement(By.Id("ad_iframe"));

// Chuyển context vào iframe
driver.SwitchTo().Frame(iframeElement);

// Bây giờ mới có thể tìm element bên trong iframe
var buttonInsideIframe = driver.FindElement(By.Id("btnInside"));
buttonInsideIframe.Click();

// Khi xong, nên switch ra lại trang chính (default content)
driver.SwitchTo().DefaultContent();
```

**Lỗi thường gặp:**

- `NoSuchElementException` dù nhìn bằng Inspect thấy rõ element.
- Nguyên nhân: **element đang nằm trong iframe mà bạn chưa SwitchTo().Frame()**.

👉 **Tư duy**: mỗi khi bạn thấy trong HTML có thẻ `<iframe>` bao quanh phần cần thao tác, hãy nghĩ ngay đến việc phải **switch iframe**.

---

### 4. Các cách tìm element (Locator)

Selenium cung cấp nhiều cách tìm element, thông qua lớp `By`:

- `By.Id`
- `By.Name`
- `By.ClassName`
- `By.TagName`
- `By.CssSelector`
- `By.XPath` (CỰC QUAN TRỌNG)

Mọi thao tác cơ bản đều bắt đầu từ:

```csharp
IWebElement element = driver.FindElement(By.Id("someId"));
```

Hoặc tìm nhiều phần tử:

```csharp
IReadOnlyCollection<IWebElement> items = driver.FindElements(By.ClassName("item"));
```

#### 4.1. By.Id

Đơn giản nhất, ưu tiên dùng nếu có thể.

HTML:

```html
<input type="text" id="username" />
```

C#:

```csharp
var usernameInput = driver.FindElement(By.Id("username"));
usernameInput.SendKeys("myuser");
```

**Ưu điểm:**

- Rất nhanh, rõ ràng, ít mơ hồ.

**Nhược điểm:**

- Nhiều web **không đặt id**, hoặc id sinh ngẫu nhiên (dynamic).

---

#### 4.2. By.Name

HTML:

```html
<input type="password" name="passwd" />
```

C#:

```csharp
var passwordInput = driver.FindElement(By.Name("passwd"));
passwordInput.SendKeys("mypassword");
```

**Lưu ý:**

- Thường thấy trong form submit truyền name-value.
- Có thể trùng lặp nhiều element cùng name → FindElement sẽ lấy element **đầu tiên** khớp.

---

#### 4.3. By.ClassName

HTML:

```html
<button class="btn btn-primary login-btn">Login</button>
```

C# (SAI – lỗi hay gặp):

```csharp
// Sai: ClassName không được chứa khoảng trắng
var btn = driver.FindElement(By.ClassName("btn btn-primary login-btn"));
```

C# (ĐÚNG):

```csharp
var btn = driver.FindElement(By.ClassName("login-btn"));
// hoặc By.ClassName("btn") nhưng dễ chọn nhầm nhiều nút
```

**Quan trọng:**

- `By.ClassName` chỉ nhận **1 class**, không phải chuỗi nhiều class cách nhau bởi space.
- Nếu bạn cần kết hợp nhiều class → dùng **CssSelector**.

---

#### 4.4. By.TagName

Ít dùng đơn lẻ, thường dùng để:

- Lấy tất cả `a`, `img`, `input`, v.v.

Ví dụ:

```csharp
var allLinks = driver.FindElements(By.TagName("a"));
Console.WriteLine("Số link trên trang: " + allLinks.Count);
```

---

#### 4.5. By.CssSelector

**CssSelector** dùng cú pháp CSS để chọn element.

Ví dụ HTML:

```html
<input type="text" id="email" class="form-control input-sm" name="email" />
```

Các cách viết CssSelector:

- Theo id: `#email`
- Theo class: `.form-control`
- Kết hợp: `input.form-control.input-sm`
- Theo attribute: `input[name='email']`

C#:

```csharp
var emailInput1 = driver.FindElement(By.CssSelector("#email"));                       // theo id
var emailInput2 = driver.FindElement(By.CssSelector("input[name='email']"));         // theo attribute
var emailInput3 = driver.FindElement(By.CssSelector("input.form-control.input-sm")); // theo nhiều class
```

**Tại sao CssSelector quan trọng?**

- Ngắn gọn, mạnh mẽ, hiệu năng tốt.
- Dùng tốt cho nhiều trường hợp không cần XPath phức tạp.

---

#### 4.6. By.XPath – CỰC QUAN TRỌNG

XPath là **ngôn ngữ truy vấn cây XML/HTML**, cho phép:

- Đi từ cha → con, từ con → cha, từ anh → em.
- Tìm theo text, attribute, vị trí index, v.v.

Ví dụ HTML:

```html
<div id="login-form">
  <input type="text" name="username" />
  <input type="password" name="password" />
  <button type="submit">Đăng nhập</button>
</div>
```

Một số XPath:

- `//input[@name='username']`
- `//div[@id='login-form']//button[@type='submit']`
- `//button[text()='Đăng nhập']`

C#:

```csharp
var usernameInput = driver.FindElement(By.XPath("//input[@name='username']"));
var loginButton   = driver.FindElement(By.XPath("//div[@id='login-form']//button[@type='submit']"));
```

👉 Phần XPath sẽ được đào sâu ở dưới (mục 5).

---

### 5. XPath từ cơ bản đến nâng cao

#### 5.1. XPath tuyệt đối vs tương đối

- **XPath tuyệt đối (absolute)**:
  - Bắt đầu từ gốc `/html/body/...`
  - Ví dụ:

    ```xpath
    /html/body/div[1]/div[2]/form/input[1]
    ```

  - **Nhược điểm**:
    - Rất dễ gãy nếu UI thay đổi một chút.

- **XPath tương đối (relative)**:
  - Bắt đầu bằng `//`, không cần đi từ root.
  - Ví dụ:

    ```xpath
    //form[@id='login']//input[@name='username']
    ```

  - **Ưu điểm**:
    - Ổn định hơn, dễ bảo trì.

👉 Trong thực tế automation: **gần như luôn luôn dùng XPath tương đối**, tránh XPath tuyệt đối.

---

#### 5.2. Chọn theo attribute đơn giản

HTML:

```html
<input type="text" id="user" name="username" placeholder="Nhập tài khoản" />
```

XPath:

- Theo id:

  ```xpath
  //input[@id='user']
  ```

- Theo name:

  ```xpath
  //input[@name='username']
  ```

- Kết hợp nhiều điều kiện:

  ```xpath
  //input[@id='user' and @name='username']
  ```

---

#### 5.3. Hàm `contains()`

Dùng khi attribute/text **không cố định hoàn toàn**, chỉ biết một phần.

Ví dụ HTML:

```html
<button class="btn btn-primary login-btn-main">Login here</button>
```

XPath dùng `contains`:

```xpath
//button[contains(@class, 'login-btn')]
```

C#:

```csharp
var loginBtn = driver.FindElement(By.XPath("//button[contains(@class, 'login-btn')]"));
loginBtn.Click();
```

**TẠI SAO dùng `contains`?**

- Class thường có nhiều giá trị, ví dụ `btn btn-primary login-btn-main`.
- Bạn không muốn viết chính xác full chuỗi, chỉ cần 1 phần đặc trưng là đủ.

---

#### 5.4. Hàm `starts-with()`

Dùng khi attribute bắt đầu bằng một chuỗi cố định, phần sau có thể thay đổi.

HTML:

```html
<input id="user_123" type="text" /> <input id="user_456" type="text" />
```

XPath:

```xpath
//input[starts-with(@id, 'user_')]
```

**Ứng dụng:**

- Khi web sinh `id` động (dynamic) nhưng phần đầu vẫn cố định.

---

#### 5.5. Hàm `text()`

Dùng khi bạn muốn chọn element theo **nội dung text hiển thị**.

HTML:

```html
<button type="submit">Đăng nhập</button>
```

XPath:

```xpath
//button[text()='Đăng nhập']
```

Hoặc kết hợp `contains`:

```xpath
//button[contains(text(), 'Đăng')]
```

Cẩn trọng:

- Một số button dùng text nằm trong `span` bên trong:

  ```html
  <button type="submit">
    <span>Đăng nhập</span>
  </button>
  ```

  Khi đó:

  ```xpath
  //button[.//span[text()='Đăng nhập']]
  ```

---

#### 5.6. XPath cho input, button, captcha (dạng text)

Giả sử HTML form login:

```html
<form id="loginForm">
  <input type="text" name="username" placeholder="Tài khoản" />
  <input type="password" name="password" placeholder="Mật khẩu" />

  <span id="captchaText">A7B9C</span>
  <input type="text" name="captchaInput" placeholder="Nhập captcha" />

  <button type="submit">Đăng nhập</button>
</form>
```

**Tìm input username:**

```xpath
//form[@id='loginForm']//input[@name='username']
```

**Tìm input password:**

```xpath
//form[@id='loginForm']//input[@name='password']
```

**Tìm text captcha:**

```xpath
//form[@id='loginForm']//span[@id='captchaText']
```

**Tìm input nhập captcha:**

```xpath
//form[@id='loginForm']//input[@name='captchaInput']
```

**Tìm nút Đăng nhập (theo text):**

```xpath
//form[@id='loginForm']//button[text()='Đăng nhập']
```

Sau này trong phần **CAPTCHA**, ta sẽ dùng:

- `GetText / Text` để đọc `A7B9C`.
- `SendKeys` để gõ lại vào input captcha.

---

### 6. Ví dụ hoàn chỉnh: tìm element bằng nhiều cách

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SeleniumCsharpBasics
{
    internal class LocatorExamples
    {
        static void Main(string[] args)
        {
            IWebDriver driver = null;

            try
            {
                var options = new ChromeOptions();
                driver = new ChromeDriver(options);
                driver.Manage().Window.Maximize();

                // Ví dụ: dùng một trang demo đơn giản
                driver.Navigate().GoToUrl("https://example.com/login-demo");

                // 1. Tìm bằng Id
                var usernameById = driver.FindElement(By.Id("username"));
                usernameById.SendKeys("user_by_id");

                // 2. Tìm bằng Name
                var passwordByName = driver.FindElement(By.Name("password"));
                passwordByName.SendKeys("pass_by_name");

                // 3. Tìm bằng CssSelector
                var usernameByCss = driver.FindElement(By.CssSelector("input[name='username']"));
                usernameByCss.Clear();
                usernameByCss.SendKeys("user_by_css");

                // 4. Tìm bằng XPath (attribute)
                var passwordByXpath = driver.FindElement(By.XPath("//input[@type='password' and @name='password']"));
                passwordByXpath.Clear();
                passwordByXpath.SendKeys("pass_by_xpath");

                // 5. Tìm nút login bằng text (XPath)
                var loginButton = driver.FindElement(By.XPath("//button[text()='Đăng nhập']"));
                loginButton.Click();

                Console.WriteLine("Đã thử nhiều cách locate element. Nhấn Enter để kết thúc.");
                Console.ReadLine();
            }
            finally
            {
                driver?.Quit();
            }
        }
    }
}
```

_(URL chỉ mang tính minh hoạ, khi học bạn hãy thay bằng một trang demo thật hoặc local app.)_

---

### 7. Lỗi thường gặp khi tìm element & cách suy nghĩ để sửa

#### 7.1. `NoSuchElementException` – Không tìm thấy element

**Nguyên nhân thường gặp:**

- Dùng sai locator (sai id, sai XPath, sai class).
- DOM chưa load xong (element chưa xuất hiện) → cần **WebDriverWait** (sẽ học kỹ ở PHẦN 5).
- Element nằm trong **iframe** nhưng bạn chưa `SwitchTo().Frame()`.

**Cách xử lý:**

1. Dùng Inspect kiểm tra lại HTML **ngay tại thời điểm element hiển thị**.
2. Thử tìm bằng console trong DevTools:
   - `document.querySelector(...)` cho CSS.
   - Hoặc dùng tab Elements → Search (Ctrl+F) với XPath.
3. Kiểm tra xem phần tử có nằm trong iframe không.
4. Dùng WebDriverWait để chờ element xuất hiện.

---

#### 7.2. Chọn nhầm element vì locator quá chung chung

Ví dụ:

```csharp
// Trên trang có 5 nút có class "btn"
var btn = driver.FindElement(By.ClassName("btn"));
btn.Click(); // Không chắc là nút bạn muốn
```

**Tại sao nguy hiểm?**

- Test có thể **click sai vị trí**, nhưng vẫn không báo lỗi → khó phát hiện.

**Cách sửa:**

- Dùng locator **đặc trưng hơn**:

  ```csharp
  var loginBtn = driver.FindElement(By.CssSelector("button.btn.login-btn"));
  // hoặc
  var loginBtn2 = driver.FindElement(By.XPath("//button[contains(@class, 'login-btn')]"));
  ```

---

#### 7.3. Dùng XPath tuyệt đối do copy từ DevTools

Chrome DevTools cho bạn “Copy XPath” kiểu:

```xpath
/html/body/div[2]/div[3]/form/input[1]
```

**Vấn đề:**

- Rất mong manh, chỉ cần thêm 1 div là gãy.

**Tư duy đúng:**

- Dùng copy XPath chỉ để “tham khảo”.
- Tự viết **XPath tương đối** dựa trên:
  - id, name, class, text.
  - cấu trúc logic (form chứa input, button).

---

### 8. Tổng kết Phần 3

Bạn cần nắm vững:

- Selenium thao tác trên **DOM Tree**, không phải ảnh giao diện.
- Dùng **Inspect Element** để xem HTML, tìm `id`, `name`, `class`, `text`.
- Hiểu **iframe** và biết khi nào phải `SwitchTo().Frame()`.
- Biết và thực hành các locator:
  - `By.Id`, `By.Name`, `By.ClassName`, `By.TagName`, `By.CssSelector`, `By.XPath`.
- Nắm được:
  - XPath tuyệt đối vs tương đối (ưu tiên **tương đối**).
  - Dùng `contains()`, `starts-with()`, `text()` để viết XPath linh hoạt.
  - Cách viết XPath cho `input`, `button`, captcha dạng text.

Từ phần sau trở đi, ta sẽ dùng những locator này để:

- **Gõ chữ, click, đọc dữ liệu**, kết hợp với **WebDriverWait** để tránh lỗi do DOM chưa load.
