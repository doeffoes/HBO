CREATE TABLE [user] (
    BSN INT PRIMARY KEY,
    first_name NVARCHAR(255) NOT NULL,
    middle_names NVARCHAR(255),
    last_name NVARCHAR(255) NOT NULL,
    date_of_birth DATE NOT NULL,
    user_name NVARCHAR(16) NOT NULL UNIQUE,
    user_type NVARCHAR(50) NOT NULL CHECK (user_type IN ('Patient', 'Medical Professional', 'Dentist', 'Admin')),
    ice_contact_name NVARCHAR(255),
    ice_contact_phone NVARCHAR(20),
    profile_picture TEXT NOT NULL,
    create_time DATETIME NOT NULL,
    last_login DATETIME,
    phone_number NVARCHAR(20) NOT NULL,
    street_name NVARCHAR(255) NOT NULL,
    address_number NVARCHAR(255) NOT NULL,
    city NVARCHAR(255) NOT NULL,
    postal_code NVARCHAR(7) NOT NULL,
    province NVARCHAR(50) NOT NULL CHECK (province IN ('Groningen', 'Fryslân', 'Drenthe', 'Overijssel', 'Flevoland', 'Gelderland', 'Utrecht', 'Noord-Holland', 'Zuid-Holland', 'Zeeland', 'Noord-Brabant', 'Limburg')),
    country_of_residence NVARCHAR(255) NOT NULL,
    insurance_policy NVARCHAR(255) NOT NULL,
    marital_status NVARCHAR(255)
);

CREATE TABLE medical_professional (
    BSN INT PRIMARY KEY FOREIGN KEY REFERENCES [user](BSN),
    BIG_number INT NOT NULL UNIQUE,
    years_of_experience INT NOT NULL,
    degrees_and_certifications TEXT NOT NULL,
    license_expiry_date DATE NOT NULL,
    languages_spoken NVARCHAR(255) NOT NULL,
    work_schedule TEXT,
    consultation_fee DECIMAL(8, 2) NOT NULL,
    availability_status NVARCHAR(50) NOT NULL CHECK (availability_status IN ('Available', 'Busy', 'On Leave')),
    contact_email NVARCHAR(255) NOT NULL,
    office_phone NVARCHAR(20) NOT NULL UNIQUE,
    clinic_address NVARCHAR(255) NOT NULL,
    review_rating DECIMAL(3, 2) NOT NULL,
    specialties TEXT NOT NULL,
    affiliated_clinics INT NOT NULL
);

CREATE TABLE insurance (
    BSN INT NOT NULL,
    policy_number VARCHAR(255) NOT NULL UNIQUE,  
    provider_name VARCHAR(255) NOT NULL,         
    coverage_description TEXT NULL,           
    start_date DATE NOT NULL,
    end_date DATE NULL,
    PRIMARY KEY (BSN),
    FOREIGN KEY (BSN) REFERENCES [user](BSN)    
);


CREATE TABLE patient (
    BSN INT PRIMARY KEY FOREIGN KEY REFERENCES [user](BSN),
    allergies NVARCHAR(255),
    medical_history TEXT NOT NULL,
    blood_type NVARCHAR(5) CHECK (blood_type IN ('A+', 'A-', 'B+', 'B-', 'AB+', 'AB-', 'O+', 'O-')),
    height INT NOT NULL,
    weight DECIMAL(5, 2) NOT NULL,
    current_medications TEXT,
    smoking_status NVARCHAR(255),
    alcohol_consumption NVARCHAR(255),
    drug_consumption NVARCHAR(255),
    exercise_routine TEXT,
    primary_physician INT NOT NULL FOREIGN KEY REFERENCES medical_professional(BSN),
    date_of_registration DATE NOT NULL,
    family_history TEXT
);

CREATE TABLE appointment (
    appointment_id INT PRIMARY KEY IDENTITY(1, 1),
    patient_BSN INT NOT NULL FOREIGN KEY REFERENCES patient(BSN),
    medical_professional_BSN INT NOT NULL FOREIGN KEY REFERENCES medical_professional(BSN),
    appointment_date_and_time DATETIME NOT NULL,
    clinic_location NVARCHAR(255) NOT NULL,
    reason_for_visit TEXT NOT NULL,
    notes_or_observations TEXT,
    status NVARCHAR(50) NOT NULL CHECK (status IN ('Scheduled', 'Completed', 'Canceled'))
);

CREATE TABLE medical_record (
    record_id INT PRIMARY KEY IDENTITY(1, 1),
    patient_BSN INT NOT NULL FOREIGN KEY REFERENCES patient(BSN),
    medical_professional_BSN INT NOT NULL FOREIGN KEY REFERENCES medical_professional(BSN),
    date_of_record DATE NOT NULL,
    diagnosis TEXT NOT NULL,
    treatment TEXT NOT NULL,
    medications_prescribed TEXT,
    test_results TEXT,
    follow_up_recommendations TEXT
);

CREATE TABLE medication (
    medication_id INT PRIMARY KEY IDENTITY(1, 1),
    name NVARCHAR(255) NOT NULL,
    scientific_name NVARCHAR(255) NOT NULL,
    type NVARCHAR(255) NOT NULL,
    brand NVARCHAR(255) NOT NULL,
    dosage NVARCHAR(255) NOT NULL,
    amount INT NOT NULL
);

CREATE TABLE prescription (
    prescription_id INT PRIMARY KEY IDENTITY(1, 1),
    patient_BSN INT NOT NULL FOREIGN KEY REFERENCES patient(BSN),
    medical_professional_BSN INT NOT NULL FOREIGN KEY REFERENCES medical_professional(BSN),
    medication INT NOT NULL FOREIGN KEY REFERENCES medication(medication_id),
    frequency NVARCHAR(255) NOT NULL,
    duration NVARCHAR(255) NOT NULL,
    date_of_issue DATE NOT NULL,
    pharmacy_information TEXT,
    start_traject DATE,
    end_traject DATE
);

CREATE TABLE invoice (
    invoice_id INT PRIMARY KEY IDENTITY(1, 1),
    patient_BSN INT NOT NULL FOREIGN KEY REFERENCES patient(BSN),
    date_issued DATE NOT NULL,
    services_rendered TEXT NOT NULL,
    total_amount DECIMAL(9, 2) NOT NULL,
    payment_status INT NOT NULL DEFAULT 0,
    payment_method NVARCHAR(255) NOT NULL
);

CREATE TABLE patient_notifications (
    notification_id INT PRIMARY KEY IDENTITY(1, 1),
    patient_bsn INT NOT NULL FOREIGN KEY REFERENCES patient(BSN),
    date_of_notification DATETIME NOT NULL,
    type NVARCHAR(255) NOT NULL,
    message TEXT NOT NULL
);

CREATE TABLE patient_messages (
    message_id INT PRIMARY KEY IDENTITY(1, 1),
    patient_bsn INT NOT NULL FOREIGN KEY REFERENCES patient(BSN),
    medical_professional_BSN INT NOT NULL FOREIGN KEY REFERENCES medical_professional(BSN),
    date_send DATETIME NOT NULL,
    message_content TEXT NOT NULL,
    reply_status INT NOT NULL
);

CREATE TABLE referral (
    referral_id INT PRIMARY KEY IDENTITY(1, 1),
    patient_BSN INT NOT NULL FOREIGN KEY REFERENCES patient(BSN),
    medical_professional_BSN INT NOT NULL FOREIGN KEY REFERENCES medical_professional(BSN),
    referred_to NVARCHAR(255) NOT NULL,
    reason_for_referral TEXT NOT NULL,
    date_of_referral DATE NOT NULL,
    referral_status INT NOT NULL DEFAULT 0
);

CREATE TABLE gp_note (
    note_id INT PRIMARY KEY IDENTITY(1, 1),
    patient_BSN INT NOT NULL FOREIGN KEY REFERENCES patient(BSN),
    general_practitioner_BSN INT NOT NULL FOREIGN KEY REFERENCES medical_professional(BSN),
    date_of_note DATE NOT NULL,
    observation_or_comment TEXT NOT NULL,
    next_step_or_plan TEXT
);

CREATE TABLE health_data (
    data_id INT PRIMARY KEY IDENTITY(1, 1),
    patient_BSN INT NOT NULL FOREIGN KEY REFERENCES patient(BSN),
    date_of_collection DATE NOT NULL,
    heart_rate INT,
    blood_pressure INT,
    cholesterol_levels INT,
    blood_sugar_levels INT,
    BMI DECIMAL(5, 2),
    sleep_patterns TEXT,
    step_count INT,
    caloric_intake INT,
    exercise_duration INT,
    mental_health_assessment TEXT,
    dietary_habits TEXT,
    substance_history TEXT
);

CREATE TABLE health_analytics_report (
    report_id INT PRIMARY KEY IDENTITY(1, 1),
    patient_BSN INT NOT NULL FOREIGN KEY REFERENCES patient(BSN),
    generated_date DATE NOT NULL,
    analysis_summary NVARCHAR(255) NOT NULL,
    health_risk_prediction TEXT,
    recommendations TEXT
);

CREATE TABLE dental_record (
    record_id INT PRIMARY KEY IDENTITY(1, 1),
    patient_bsn INT NOT NULL FOREIGN KEY REFERENCES patient(BSN),
    medical_professional_BSN INT NOT NULL FOREIGN KEY REFERENCES medical_professional(BSN),
    date_of_record DATE NOT NULL,
    dental_diagnosis TEXT NOT NULL,
    treatment_provided TEXT,
    teeth_cleaned INT NOT NULL,
    x_ray_results TEXT,
    next_dental_appointment DATETIME
);

CREATE TABLE dental_procedure (
    procedure_id INT PRIMARY KEY IDENTITY(1, 1),
    patient_BSN INT NOT NULL FOREIGN KEY REFERENCES patient(BSN),
    medical_professional_BSN INT NOT NULL FOREIGN KEY REFERENCES medical_professional(BSN),
    procedure_name NVARCHAR(255) NOT NULL,
    date_of_procedure DATE NOT NULL,
    cost DECIMAL(9, 2) NOT NULL,
    materials_used NVARCHAR(255),
    anesthesia_used NVARCHAR(255)
);

CREATE TABLE medical_test (
    test_id INT PRIMARY KEY IDENTITY(1, 1),
    patient_BSN INT NOT NULL FOREIGN KEY REFERENCES patient(BSN),
    medical_professional_bsn INT NOT NULL FOREIGN KEY REFERENCES medical_professional(BSN),
    test_name NVARCHAR(255) NOT NULL,
    date_of_test DATE NOT NULL,
    results TEXT,
    date_of_results DATE,
    lab_information TEXT NOT NULL
);

CREATE TABLE clinic (
    clinic_id INT PRIMARY KEY IDENTITY(1, 1),
    clinic_name NVARCHAR(255) NOT NULL,
    address NVARCHAR(255) NOT NULL,
    contact_information NVARCHAR(255) NOT NULL,
    specialties_offered TEXT NOT NULL
);

CREATE TABLE medical_professional_clinic (
    medical_professional_BSN INT NOT NULL FOREIGN KEY REFERENCES medical_professional(BSN),
    clinic_id INT NOT NULL FOREIGN KEY REFERENCES clinic(clinic_id),
    PRIMARY KEY (medical_professional_BSN, clinic_id)
);

CREATE TABLE passwords (
    user_id INT PRIMARY KEY FOREIGN KEY REFERENCES [user](BSN),
    password NVARCHAR(128) NOT NULL,
    [current] INT NOT NULL DEFAULT 1
);

CREATE TABLE logs (
    log_id INT PRIMARY KEY IDENTITY(1, 1),
    user_id INT NOT NULL FOREIGN KEY REFERENCES [user](BSN),
    log_content TEXT NOT NULL,
    timestamp DATETIME NOT NULL
);

CREATE TABLE session (
    session_id NVARCHAR(64) PRIMARY KEY,
    BSN INT NOT NULL FOREIGN KEY REFERENCES [user](BSN),
    session_end DATETIME
);
