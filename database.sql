-- Membuat database
CREATE DATABASE IF NOT EXISTS library_db;
USE library_db;

-- Tabel 1: books
CREATE TABLE IF NOT EXISTS books (
    id INT PRIMARY KEY AUTO_INCREMENT,
    title VARCHAR(255) NOT NULL,
    author VARCHAR(150) NOT NULL,
    isbn VARCHAR(20) UNIQUE NOT NULL,
    publisher VARCHAR(150),
    year_published INT,
    stock INT DEFAULT 1,
    available_stock INT DEFAULT 1,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_title (title),
    INDEX idx_author (author),
    INDEX idx_isbn (isbn)
);

-- Tabel 2: members
CREATE TABLE IF NOT EXISTS members (
    id INT PRIMARY KEY AUTO_INCREMENT,
    member_number VARCHAR(20) UNIQUE NOT NULL,
    full_name VARCHAR(150) NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    phone VARCHAR(15),
    address TEXT,
    membership_date DATE DEFAULT (CURRENT_DATE),
    is_active BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_member_number (member_number),
    INDEX idx_email (email),
    INDEX idx_full_name (full_name)
);

-- Tabel 3: borrowings
CREATE TABLE IF NOT EXISTS borrowings (
    id INT PRIMARY KEY AUTO_INCREMENT,
    book_id INT NOT NULL,
    member_id INT NOT NULL,
    borrow_date DATE NOT NULL,
    due_date DATE NOT NULL,
    return_date DATE,
    status ENUM('borrowed', 'returned', 'overdue') DEFAULT 'borrowed',
    fine_amount DECIMAL(10,2) DEFAULT 0.00,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (book_id) REFERENCES books(id) ON DELETE RESTRICT,
    FOREIGN KEY (member_id) REFERENCES members(id) ON DELETE RESTRICT,
    INDEX idx_status (status),
    INDEX idx_borrow_date (borrow_date),
    INDEX idx_due_date (due_date)
);

-- Sample Data Books (5 rows)
INSERT INTO books (title, author, isbn, publisher, year_published, stock, available_stock) VALUES
('Atomic Habits', 'James Clear', '9780735211292', 'Penguin Random House', 2018, 5, 5),
('The Psychology of Money', 'Morgan Housel', '9780857197689', 'Harriman House', 2020, 3, 3),
('Deep Work', 'Cal Newport', '9781455586691', 'Grand Central Publishing', 2016, 4, 4),
('The Pragmatic Programmer', 'David Thomas', '9780201616224', 'Addison-Wesley', 1999, 2, 2),
('Clean Code', 'Robert C. Martin', '9780132350884', 'Prentice Hall', 2008, 3, 3);

-- Sample Data Members (5 rows)
INSERT INTO members (member_number, full_name, email, phone, address) VALUES
('LIB001', 'Budi Santoso', 'budi.santoso@email.com', '081234567890', 'Jl. Merdeka No. 123, Surabaya'),
('LIB002', 'Siti Rahayu', 'siti.rahayu@email.com', '081234567891', 'Jl. Diponegoro No. 45, Jakarta'),
('LIB003', 'Ahmad Fauzi', 'ahmad.fauzi@email.com', '081234567892', 'Jl. Sudirman No. 67, Bandung'),
('LIB004', 'Dewi Lestari', 'dewi.lestari@email.com', '081234567893', 'Jl. Hasanuddin No. 89, Semarang'),
('LIB005', 'Rizky Pratama', 'rizky.pratama@email.com', '081234567894', 'Jl. Pahlawan No. 12, Yogyakarta');

-- Sample Data Borrowings (5 rows)
INSERT INTO borrowings (book_id, member_id, borrow_date, due_date, status) VALUES
(1, 1, '2024-01-15', '2024-01-29', 'returned'),
(2, 2, '2024-02-01', '2024-02-15', 'returned'),
(3, 3, '2024-03-10', '2024-03-24', 'borrowed'),
(4, 4, '2024-03-15', '2024-03-29', 'borrowed'),
(1, 5, '2024-03-20', '2024-04-03', 'borrowed');