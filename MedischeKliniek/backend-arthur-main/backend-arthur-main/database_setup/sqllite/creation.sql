CREATE TABLE "user" (
    BSN INTEGER PRIMARY KEY,
    first_name TEXT NOT NULL,
    middle_names TEXT,
    last_name TEXT NOT NULL,
    date_of_birth DATE NOT NULL,
    user_name TEXT NOT NULL UNIQUE,
    user_type TEXT NOT NULL CHECK (user_type IN ('Patient', 'Medical Professional', 'Dentist', 'Admin')),
    ice_contact_name TEXT,
    ice_contact_phone TEXT,
    profile_picture TEXT NOT NULL,
    create_time DATETIME NOT NULL,
    last_login DATETIME,
    phone_number TEXT NOT NULL,
    street_name TEXT NOT NULL,
    address_number TEXT NOT NULL,
    city TEXT NOT NULL,
    postal_code TEXT NOT NULL,
    province TEXT NOT NULL CHECK (province IN ('Groningen', 'Fryslân', 'Drenthe', 'Overijssel', 'Flevoland', 'Gelderland', 'Utrecht', 'Noord-Holland', 'Zuid-Holland', 'Zeeland', 'Noord-Brabant', 'Limburg')),
    country_of_residence TEXT NOT NULL,
    insurance_policy TEXT NOT NULL,
    marital_status TEXT
);

CREATE TABLE medical_professional (
    BSN INTEGER PRIMARY KEY,
    BIG_number INTEGER NOT NULL UNIQUE,
    years_of_experience INTEGER NOT NULL,
    degrees_and_certifications TEXT NOT NULL,
    license_expiry_date DATE NOT NULL,
    languages_spoken TEXT NOT NULL,
    work_schedule TEXT,
    consultation_fee DECIMAL(8, 2) NOT NULL,
    availability_status TEXT NOT NULL CHECK (availability_status IN ('Available', 'Busy', 'On Leave')),
    contact_email TEXT NOT NULL,
    office_phone TEXT NOT NULL UNIQUE,
    clinic_address TEXT NOT NULL,
    review_rating DECIMAL(3, 2) NOT NULL,
    specialties TEXT NOT NULL,
    affiliated_clinics INTEGER NOT NULL,
    FOREIGN KEY (BSN) REFERENCES "user" (BSN)
);

CREATE TABLE patient (
    BSN INTEGER PRIMARY KEY,
    allergies TEXT,
    medical_history TEXT NOT NULL,
    blood_type TEXT CHECK (blood_type IN ('A+', 'A-', 'B+', 'B-', 'AB+', 'AB-', 'O+', 'O-')),
    height INTEGER NOT NULL,
    weight DECIMAL(5, 2) NOT NULL,
    current_medications TEXT,
    smoking_status TEXT,
    alcohol_consumption TEXT,
    drug_consumption TEXT,
    exercise_routine TEXT,
    primary_physician INTEGER NOT NULL,
    date_of_registration DATE NOT NULL,
    family_history TEXT,
    FOREIGN KEY (BSN) REFERENCES "user" (BSN),
    FOREIGN KEY (primary_physician) REFERENCES medical_professional (BSN)
);

CREATE TABLE appointment (
    appointment_id INTEGER PRIMARY KEY AUTOINCREMENT,
    patient_BSN INTEGER NOT NULL,
    medical_professional_BSN INTEGER NOT NULL,
    appointment_date_and_time DATETIME NOT NULL,
    clinic_location TEXT NOT NULL,
    reason_for_visit TEXT NOT NULL,
    notes_or_observations TEXT,
    status TEXT NOT NULL CHECK (status IN ('Scheduled', 'Completed', 'Canceled')),
    FOREIGN KEY (patient_BSN) REFERENCES patient (BSN),
    FOREIGN KEY (medical_professional_BSN) REFERENCES medical_professional (BSN)
);

CREATE TABLE medical_record (
    record_id INTEGER PRIMARY KEY AUTOINCREMENT,
    patient_BSN INTEGER NOT NULL,
    medical_professional_BSN INTEGER NOT NULL,
    date_of_record DATE NOT NULL,
    diagnosis TEXT NOT NULL,
    treatment TEXT NOT NULL,
    medications_prescribed TEXT,
    test_results TEXT,
    follow_up_recommendations TEXT,
    FOREIGN KEY (patient_BSN) REFERENCES patient (BSN),
    FOREIGN KEY (medical_professional_BSN) REFERENCES medical_professional (BSN)
);

CREATE TABLE medication (
    medication_id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL,
    scientific_name TEXT NOT NULL,
    type TEXT NOT NULL,
    brand TEXT NOT NULL,
    dosage TEXT NOT NULL,
    amount INTEGER NOT NULL
);

CREATE TABLE prescription (
    prescription_id INTEGER PRIMARY KEY AUTOINCREMENT,
    patient_BSN INTEGER NOT NULL,
    medical_professional_BSN INTEGER NOT NULL,
    medication INTEGER NOT NULL,
    frequency TEXT NOT NULL,
    duration TEXT NOT NULL,
    date_of_issue DATE NOT NULL,
    pharmacy_information TEXT,
    start_traject DATE,
    end_traject DATE,
    FOREIGN KEY (patient_BSN) REFERENCES patient (BSN),
    FOREIGN KEY (medical_professional_BSN) REFERENCES medical_professional (BSN),
    FOREIGN KEY (medication) REFERENCES medication (medication_id)
);

CREATE TABLE invoice (
    invoice_id INTEGER PRIMARY KEY AUTOINCREMENT,
    patient_BSN INTEGER NOT NULL,
    date_issued DATE NOT NULL,
    services_rendered TEXT NOT NULL,
    total_amount DECIMAL(9, 2) NOT NULL,
    payment_status INTEGER NOT NULL DEFAULT 0,
    payment_method TEXT NOT NULL,
    FOREIGN KEY (patient_BSN) REFERENCES patient (BSN)
);

CREATE TABLE patient_notifications (
    notification_id INTEGER PRIMARY KEY AUTOINCREMENT,
    patient_bsn INTEGER NOT NULL,
    date_of_notification DATETIME NOT NULL,
    type TEXT NOT NULL,
    message TEXT NOT NULL,
    FOREIGN KEY (patient_bsn) REFERENCES patient (BSN)
);

CREATE TABLE patient_messages (
    message_id INTEGER PRIMARY KEY AUTOINCREMENT,
    patient_bsn INTEGER NOT NULL,
    medical_professional_BSN INTEGER NOT NULL,
    date_send DATETIME NOT NULL,
    message_content TEXT NOT NULL,
    reply_status INTEGER NOT NULL,
    FOREIGN KEY (patient_bsn) REFERENCES patient (BSN),
    FOREIGN KEY (medical_professional_BSN) REFERENCES medical_professional (BSN)
);

CREATE TABLE referral (
    referral_id INTEGER PRIMARY KEY AUTOINCREMENT,
    patient_BSN INTEGER NOT NULL,
    medical_professional_BSN INTEGER NOT NULL,
    referred_to TEXT NOT NULL,
    reason_for_referral TEXT NOT NULL,
    date_of_referral DATE NOT NULL,
    referral_status INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (patient_BSN) REFERENCES patient (BSN),
    FOREIGN KEY (medical_professional_BSN) REFERENCES medical_professional (BSN)
);

CREATE TABLE gp_note (
    note_id INTEGER PRIMARY KEY AUTOINCREMENT,
    patient_BSN INTEGER NOT NULL,
    general_practitioner_BSN INTEGER NOT NULL,
    date_of_note DATE NOT NULL,
    observation_or_comment TEXT NOT NULL,
    next_step_or_plan TEXT,
    FOREIGN KEY (patient_BSN) REFERENCES patient (BSN),
    FOREIGN KEY (general_practitioner_BSN) REFERENCES medical_professional (BSN)
);

CREATE TABLE health_data (
    data_id INTEGER PRIMARY KEY AUTOINCREMENT,
    patient_BSN INTEGER NOT NULL,
    date_of_collection DATE NOT NULL,
    heart_rate INTEGER,
    blood_pressure INTEGER,
    cholesterol_levels INTEGER,
    blood_sugar_levels INTEGER,
    BMI DECIMAL(5, 2),
    sleep_patterns TEXT,
    step_count INTEGER,
    caloric_intake INTEGER,
    exercise_duration INTEGER,
    mental_health_assessment TEXT,
    dietary_habits TEXT,
    substance_history TEXT,
    FOREIGN KEY (patient_BSN) REFERENCES patient (BSN)
);

CREATE TABLE health_analytics_report (
    report_id INTEGER PRIMARY KEY AUTOINCREMENT,
    patient_BSN INTEGER NOT NULL,
    generated_date DATE NOT NULL,
    analysis_summary TEXT NOT NULL,
    health_risk_prediction TEXT,
    recommendations TEXT,
    FOREIGN KEY (patient_BSN) REFERENCES patient (BSN)
);

CREATE TABLE dental_record (
    record_id INTEGER PRIMARY KEY AUTOINCREMENT,
    patient_bsn INTEGER NOT NULL,
    medical_professional_BSN INTEGER NOT NULL,
    date_of_record DATE NOT NULL,
    dental_diagnosis TEXT NOT NULL,
    treatment_provided TEXT,
    teeth_cleaned INTEGER NOT NULL,
    x_ray_results TEXT,
    next_dental_appointment DATETIME,
    FOREIGN KEY (patient_bsn) REFERENCES patient (BSN),
    FOREIGN KEY (medical_professional_BSN) REFERENCES medical_professional (BSN)
);

CREATE TABLE dental_procedure (
    procedure_id INTEGER PRIMARY KEY AUTOINCREMENT,
    patient_BSN INTEGER NOT NULL,
    medical_professional_BSN INTEGER NOT NULL,
    procedure_name TEXT NOT NULL,
    date_of_procedure DATE NOT NULL,
    cost DECIMAL(9, 2) NOT NULL,
    materials_used TEXT,
    anesthesia_used TEXT,
    FOREIGN KEY (patient_BSN) REFERENCES patient (BSN),
    FOREIGN KEY (medical_professional_BSN) REFERENCES medical_professional (BSN)
);

CREATE TABLE medical_test (
    test_id INTEGER PRIMARY KEY AUTOINCREMENT,
    patient_BSN INTEGER NOT NULL,
    medical_professional_bsn INTEGER NOT NULL,
    test_name TEXT NOT NULL,
    date_of_test DATE NOT NULL,
    results TEXT,
    date_of_results DATE,
    lab_information TEXT NOT NULL,
    FOREIGN KEY (patient_BSN) REFERENCES patient (BSN),
    FOREIGN KEY (medical_professional_bsn) REFERENCES medical_professional (BSN)
);

CREATE TABLE clinic (
    clinic_id INTEGER PRIMARY KEY AUTOINCREMENT,
    clinic_name TEXT NOT NULL,
    address TEXT NOT NULL,
    contact_information TEXT NOT NULL,
    specialties_offered TEXT NOT NULL
);

CREATE TABLE medical_professional_clinic (
    medical_professional_BSN INTEGER NOT NULL,
    clinic_id INTEGER NOT NULL,
    PRIMARY KEY (medical_professional_BSN, clinic_id),
    FOREIGN KEY (medical_professional_BSN) REFERENCES medical_professional (BSN),
    FOREIGN KEY (clinic_id) REFERENCES clinic (clinic_id)
);

CREATE TABLE passwords (
    user_id INTEGER PRIMARY KEY,
    password TEXT NOT NULL,
    "current" INTEGER NOT NULL DEFAULT 1,
    FOREIGN KEY (user_id) REFERENCES "user" (BSN)
);

CREATE TABLE logs (
    log_id INTEGER PRIMARY KEY AUTOINCREMENT,
    user_id INTEGER NOT NULL,
    log_content TEXT NOT NULL,
    timestamp DATETIME NOT NULL,
    FOREIGN KEY (user_id) REFERENCES "user" (BSN)
);

CREATE TABLE session (
    session_id TEXT PRIMARY KEY,
    BSN INTEGER NOT NULL,
    session_end DATETIME,
    FOREIGN KEY (BSN) REFERENCES "user" (BSN)
);

CREATE TABLE insurance (
    BSN INTEGER NOT NULL,
    policy_number TEXT NOT NULL UNIQUE,
    provider_name TEXT NOT NULL,
    coverage_description TEXT,
    start_date DATE NOT NULL,
    end_date DATE,
    PRIMARY KEY (BSN),
    FOREIGN KEY (BSN) REFERENCES "user"(BSN)
);