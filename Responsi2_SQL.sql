DROP TABLE proyek;
DROP TABLE developer;

CREATE TABLE proyek(
	id_proyek VARCHAR PRIMARY KEY,
	nama_proyek VARCHAR(50) NOT NULL,
	client VARCHAR(50) NOT NULL,
	budget NUMERIC(12,2)
);

CREATE TABLE developer (
	id_dev CHAR(6) PRIMARY KEY,
	nama_dev VARCHAR(30) NOT NULL,
	status_kontrak VARCHAR(30) NOT NULL,
	fitur_selesai INTEGER NOT NULL,
	jumlah_bug INTEGER NOT NULL,
	fk_dev_proyek VARCHAR
);



CREATE OR REPLACE FUNCTION add_developer(
	in_id_dev CHAR(6),
	in_nama_dev CHAR(30),
	in_id_proyek INTEGER
)
RETURNS INTEGER AS $$
BEGIN 
	IF EXISTS (SELECT 1 FROM developer WHERE id_dev = in_id_dev) THEN RETURN 409;
	ELSE 
		INSERT INTO developer (id_dev, nama_dev, id_proyek) VALUES (in_id_proyek, in_nama_dev, in_id_proyek);
		RETURN 201;
	END IF;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION edit_developer(
	in_id_dev CHAR(6),
	in_nama_dev CHAR(30),
	in_id_proyek INTEGER
)
RETURNS INTEGER AS $$
BEGIN
	IF EXISTS (SELECT 1 FROM developer WHERE id_dev = in_id_dev) 
	THEN UPDATE developer
		SET nam_dev = in_nama_dev, id_dev = in_id_dev
		WHERE id_dev = in_id_dev;
		RETURN 200;
	ELSE 
		RETURN 404;
	END IF;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION delete_developer(
	in_id_dev CHAR(6)
)
RETURNS INTEGER AS $$
BEGIN
	IF EXISTS (SELECT 1 FROM developer WHERE id_dev = in_id_dev)
	THEN DELETE FROM developer WHERE id_dev = in_id_dev;
	RETURN 204;

	ELSE 
		RETURN 404;
	END IF;
END;
$$ LANGUAGE plpgsql;

INSERT INTO proyek (id_proyek, nama_proyek, client, budget) VALUES
('P01', 'Web Company Profile', 'CV Sejahtera', 8000000),
('P02', 'Sistem Parkir QR', 'Dinas Perhubungan', 15000000),
('P03', 'IoT Agriculture App', 'Tani Maju Indonesia', 25000000),
('P04', 'E-Commerce Startup', 'PT Maju Mundur', 100000000),
('P05', 'AI Fraud Detection', 'Unicorn Fintech', 150000000)

INSERT INTO developer (id_dev, nama_dev, status_kontrak, fitur_selesai, jumlah_bug, fk_dev_proyek) VALUES
('D01', 'Developer Satu', 'freelance', '10', '2', 'P01'),
('D02', 'Developer Dua', 'full time', '11', '7', 'P03'),
('D03', 'Developer Tiga', 'freelance', '12', '3', 'P05'),
('D04', 'Developer Empat', 'full time', '13', '1', 'P04'),
('D05', 'Developer Lima', 'freelance', '14', '7', 'P02')