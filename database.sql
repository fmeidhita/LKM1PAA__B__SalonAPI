-- menghapus jika tebel suda ada
DROP TABLE IF EXISTS booking;
DROP TABLE IF EXISTS stylist;
DROP TABLE IF EXISTS users;

-- membuat tabel
CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    nama VARCHAR(100) NOT NULL,
    no_hp VARCHAR(20) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP
);

CREATE TABLE stylist (
    id SERIAL PRIMARY KEY,
    nama VARCHAR(100) NOT NULL,
    keahlian VARCHAR(100),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE booking (
    id SERIAL PRIMARY KEY,
    tanggal DATE NOT NULL,
    jam TIME NOT NULL,
    user_id INTEGER NOT NULL,
    stylist_id INTEGER NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_booking_user 
    FOREIGN KEY (user_id) REFERENCES users(id),

    CONSTRAINT fk_booking_stylist 
    FOREIGN KEY (stylist_id) REFERENCES stylist(id)
);

-- sample data
INSERT INTO users (nama, no_hp) VALUES
('Meidhita', '0811'),
('Adilla', '0833'),
('Ara', '0844'),
('Alifia', '0877'),
('Novian', '0855'),
('Diva', '0865'),
('Nazwa', '0811');

INSERT INTO stylist (nama, keahlian) VALUES
('Andi', 'Potong Rambut'),
('Budi', 'Hair Coloring'),
('Citra', 'Styling'),
('Dina', 'Hair Spa'),
('Eka', 'Smoothing');

INSERT INTO booking (tanggal, jam, user_id, stylist_id) VALUES
('2026-04-21', '10:00:00', 1, 1),
('2026-04-21', '11:00:00', 2, 2),
('2026-04-21', '12:00:00', 3, 3),
('2026-04-21', '13:00:00', 4, 4),
('2026-04-21', '14:00:00', 5, 5),
('2026-04-22', '11:00:00', 2, 4);