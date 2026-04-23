## PHẦN 9 – PROJECT NHỎ TỔNG HỢP PYTHON CORE

Mục tiêu:

- Áp dụng tổng hợp:
  - Biến, hàm, điều kiện, vòng lặp.
  - List, dict, file, exception.
  - OOP cơ bản.
- Làm ít nhất **1 project console**:
  - Quản lý sinh viên.
  - Ứng dụng nhỏ xử lý file.
  - Có refactor & tối ưu code.

> Phần này mang tính **thực hành**. Bạn nên mở IDE/code editor, vừa đọc vừa code.

---

### 1. Project: Quản lý sinh viên (console)

Yêu cầu cơ bản:

- Quản lý danh sách sinh viên với các thông tin:
  - Mã sinh viên.
  - Họ tên.
  - Điểm.
- Chức năng:
  - Thêm sinh viên.
  - Xem danh sách.
  - Tìm sinh viên theo mã.
  - Xóa sinh viên theo mã.
  - Lưu & tải dữ liệu từ file (text hoặc JSON).

---

#### 1.1. Thiết kế dữ liệu

Bạn có thể chọn:

- Cách 1: dùng **dict** + list (như các phần trước):

```python
student = {"id": "SV001", "name": "An", "score": 8.5}
students = [student1, student2, ...]
```

- Cách 2 (gợi ý tốt hơn): dùng **class Student**:

```python
class Student:
    def __init__(self, student_id, name, score):
        self.student_id = student_id
        self.name = name
        self.score = score

    def __str__(self):
        status = "Đậu" if self.score >= 5.0 else "Rớt"
        return f"{self.student_id} - {self.name} - {self.score} - {status}"
```

Chúng ta sẽ dùng **class + list** cho sạch.

---

#### 1.2. Các hàm xử lý chính

Gợi ý cấu trúc:

```python
def add_student(students):
    ...

def find_student(students, student_id):
    ...

def delete_student(students, student_id):
    ...

def print_students(students):
    ...

def save_students(students, filename):
    ...

def load_students(filename):
    ...
```

Code mẫu (rút gọn, bạn có thể mở rộng):

```python
class Student:
    def __init__(self, student_id, name, score):
        self.student_id = student_id
        self.name = name
        self.score = score

    def __str__(self):
        status = "Đậu" if self.score >= 5.0 else "Rớt"
        return f"{self.student_id} - {self.name} - {self.score} - {status}"


def add_student(students):
    sid = input("Mã SV: ")
    name = input("Tên: ")
    score_str = input("Điểm: ")

    try:
        score = float(score_str)
    except ValueError:
        print("Điểm không hợp lệ, đặt về 0.")
        score = 0.0

    s = Student(sid, name, score)
    students.append(s)
    print("Đã thêm sinh viên.")


def find_student(students, student_id):
    for s in students:
        if s.student_id == student_id:
            return s
    return None


def delete_student(students, student_id):
    s = find_student(students, student_id)
    if s:
        students.remove(s)
        print("Đã xóa sinh viên.")
    else:
        print("Không tìm thấy sinh viên.")


def print_students(students):
    if not students:
        print("Danh sách rỗng.")
        return
    for s in students:
        print(s)
```

---

#### 1.3. Lưu & tải dữ liệu (file text đơn giản)

```python
def save_students(students, filename="students_db.txt"):
    with open(filename, "w", encoding="utf-8") as f:
        for s in students:
            line = f"{s.student_id},{s.name},{s.score}\n"
            f.write(line)
    print("Đã lưu danh sách sinh viên.")


def load_students(filename="students_db.txt"):
    students = []
    try:
        with open(filename, "r", encoding="utf-8") as f:
            for line in f:
                line = line.strip()
                if not line:
                    continue
                sid, name, score_str = line.split(",")
                try:
                    score = float(score_str)
                except ValueError:
                    score = 0.0
                s = Student(sid, name, score)
                students.append(s)
    except FileNotFoundError:
        print("Chưa có file dữ liệu, bắt đầu với danh sách rỗng.")
    return students
```

---

#### 1.4. Menu chương trình (console)

```python
def main():
    students = load_students()

    while True:
        print("\n=== QUẢN LÝ SINH VIÊN ===")
        print("1. Xem danh sách")
        print("2. Thêm sinh viên")
        print("3. Tìm sinh viên theo mã")
        print("4. Xóa sinh viên theo mã")
        print("5. Lưu & Thoát")
        choice = input("Chọn: ")

        if choice == "1":
            print_students(students)
        elif choice == "2":
            add_student(students)
        elif choice == "3":
            sid = input("Nhập mã SV cần tìm: ")
            s = find_student(students, sid)
            if s:
                print("Tìm thấy:", s)
            else:
                print("Không tìm thấy.")
        elif choice == "4":
            sid = input("Nhập mã SV cần xóa: ")
            delete_student(students, sid)
        elif choice == "5":
            save_students(students)
            print("Thoát...")
            break
        else:
            print("Lựa chọn không hợp lệ, vui lòng chọn lại.")


if __name__ == "__main__":
    main()
```

Ở đây bạn đã áp dụng:

- Hàm, OOP.
- List + file.
- Xử lý lỗi (try/except).
- Vòng lặp & menu.

---

### 2. Project: Ứng dụng xử lý file nhỏ

Ví dụ: **trình phân tích log đơn giản**.

Yêu cầu:

- Cho file `access.log` (mỗi dòng là 1 request).
- Viết tool:
  - Đếm tổng số dòng.
  - Đếm số dòng chứa một từ khóa (ví dụ: `"ERROR"`).
  - Ghi kết quả ra file `report.txt`.

Code gợi ý:

```python
def analyze_log(input_file, keyword, output_file):
    total = 0
    match = 0

    with open(input_file, "r", encoding="utf-8") as f:
        for line in f:
            total += 1
            if keyword in line:
                match += 1

    with open(output_file, "w", encoding="utf-8") as f:
        f.write(f"Tổng số dòng: {total}\n")
        f.write(f"Số dòng chứa '{keyword}': {match}\n")


def main():
    input_file = input("Nhập đường dẫn file log: ")
    keyword = input("Nhập từ khóa cần tìm: ")
    output_file = "report.txt"

    try:
        analyze_log(input_file, keyword, output_file)
        print("Đã phân tích xong. Kết quả lưu trong", output_file)
    except FileNotFoundError:
        print("Không tìm thấy file log.")


if __name__ == "__main__":
    main()
```

Bạn có thể mở rộng:

- Thống kê nhiều loại keyword.
- Lọc theo ngày giờ, v.v.

---

### 3. Áp dụng OOP + list + dict + refactor

Sau khi code xong 1 project:

1. **Xem lại code**:
   - Có chỗ nào lặp không?
   - Có hàm nào làm quá nhiều việc không?
2. **Refactor** (tái cấu trúc):
   - Tách hàm.
   - Đặt tên biến, hàm, class rõ nghĩa.
   - Thêm docstring cho các hàm quan trọng.
3. Kiểm tra:
   - Case nhập sai (rỗng, ký tự, file không tồn tại,…).
   - Ví dụ:
     - Người dùng nhập `abc` khi chương trình yêu cầu số.

Bạn có thể:

- Áp dụng decorator `@log_call` (từ PHẦN 8) cho 1 số hàm để log lại quá trình.
- Dùng dataclass cho `Student` nếu thích.

---

### 4. Gợi ý hướng phát triển sau project

- Nếu thích **automation**:
  - Kết hợp Python + Selenium (tương tự giáo trình Selenium C#).
- Nếu thích **data**:
  - Học tiếp NumPy, Pandas.
  - Dùng Python đọc file CSV, Excel, xử lý dữ liệu.
- Nếu thích **backend**:
  - Học Flask / FastAPI / Django.
  - Viết API, web service.

Điểm chung:

- Tất cả đều dựa trên:
  - Python core (biến, hàm, OOP, list/dict, file, exception) mà bạn đã học và thực hành qua các project nhỏ này.

---

### 5. BÀI TẬP TỰ CHỌN PROJECT

Chọn 1 trong các ý tưởng sau (hoặc tự nghĩ thêm):

- **To-do list console**:
  - Thêm / sửa / xoá task.
  - Lưu ra file JSON.
- **Quản lý kho hàng**:
  - Sản phẩm: id, tên, giá, số lượng.
  - Nhập/xuất hàng.
  - Tính tổng giá trị tồn kho.
- **Sổ tay từ vựng**:
  - Từ tiếng Anh, nghĩa tiếng Việt, ví dụ.
  - Tìm kiếm theo từ/cụm từ.

Yêu cầu chung:

- Phải dùng:
  - OOP (ít nhất 1 class).
  - list/dict.
  - File để lưu dữ liệu.
  - Xử lý lỗi nhập liệu cơ bản.

---

### 6. Tổng kết PHẦN 9 & TOÀN LỘ TRÌNH PYTHON CORE

Đến đây, nếu bạn đã:

- Đi qua PHẦN 1 → PHẦN 8.
- Hoàn thành ít nhất 1 project nhỏ trong PHẦN 9.

Thì bạn đã có:

- **Nền tảng Python core vững**:
  - Kiểu dữ liệu, hàm, OOP, list/dict/set/tuple.
  - File, exception, module, venv, pip.
  - Kỹ năng tổ chức code, refactor.

Từ đây, bạn hoàn toàn có thể:

- Bắt đầu học **Selenium Python**, **web backend**, hoặc **data/AI**.
- Nếu bạn muốn, mình có thể:
  - Cùng bạn thiết kế chi tiết **1 project Python cụ thể** (VD: quản lý sinh viên với JSON + menu nâng cao).
  - Hoặc build 1 tool automation nhỏ bằng **Python + Selenium** theo phong cách giống giáo trình Selenium C#. 

