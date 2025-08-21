INSERT INTO "user" (
    BSN, 
    first_name, 
    middle_names, 
    last_name, 
    date_of_birth, 
    user_name, 
    user_type, 
    ice_contact_name, 
    ice_contact_phone, 
    profile_picture, 
    create_time, 
    last_login, 
    phone_number, 
    street_name, 
    address_number, 
    city, 
    postal_code, 
    province, 
    country_of_residence, 
    insurance_policy, 
    marital_status
) VALUES (
    987654321,          -- BSN (must be unique)
    'Alice',            -- first_name
    'B.',               -- middle_names
    'Smith',            -- last_name
    '1985-05-15',       -- date_of_birth
    'alice_smith',      -- user_name (must be unique)
    'Medical Professional', -- user_type
    'Bob Smith',        -- ice_contact_name
    '+31618633876',     -- ice_contact_phone
    'default_profile.jpg', -- profile_picture
    CURRENT_TIMESTAMP,  -- create_time (equivalent to GETDATE() in SQLite)
    NULL,               -- last_login
    '+31618633816',     -- phone_number
    'Health Avenue',    -- street_name
    '456',              -- address_number
    'Rotterdam',        -- city
    '3000AB',           -- postal_code
    'Zuid-Holland',     -- province
    'Netherlands',      -- country_of_residence
    'NL987654321',      -- insurance_policy (can be NULL if not applicable)
    'Married'           -- marital_status (can be NULL if not applicable)
);


INSERT INTO medical_professional (
    BSN, 
    BIG_number, 
    years_of_experience, 
    degrees_and_certifications, 
    license_expiry_date, 
    languages_spoken, 
    work_schedule, 
    consultation_fee, 
    availability_status, 
    contact_email, 
    office_phone, 
    clinic_address, 
    review_rating, 
    specialties, 
    affiliated_clinics
) VALUES (
    987654321,          -- BSN
    123456,             -- BIG_number
    5,                  -- years_of_experience
    'MD',               -- degrees_and_certifications
    '2025-01-01',       -- license_expiry_date
    'Dutch, English',   -- languages_spoken
    'Mon-Fri 9-5',      -- work_schedule
    50.00,              -- consultation_fee
    'Available',        -- availability_status
    'doc@example.com',  -- contact_email
    '+31618633891',     -- office_phone
    'Clinic Address',    -- clinic_address
    4.5,                -- review_rating
    'General Practitioner', -- specialties
    1                   -- affiliated_clinics
);

INSERT INTO "user" (
    BSN, 
    first_name, 
    middle_names, 
    last_name, 
    date_of_birth, 
    user_name, 
    user_type, 
    ice_contact_name, 
    ice_contact_phone, 
    profile_picture, 
    create_time, 
    last_login, 
    phone_number, 
    street_name, 
    address_number, 
    city, 
    postal_code, 
    province, 
    country_of_residence, 
    insurance_policy, 
    marital_status
) VALUES (
    123456789,          -- BSN
    'John',             -- first_name
    'Michael',          -- middle_names
    'Doe',              -- last_name
    '1990-01-01',       -- date_of_birth
    'john_doe',         -- user_name
    'Patient',          -- user_type
    'Jane Doe',         -- ice_contact_name
    '+31618633899',     -- ice_contact_phone
    'default_profile.jpg', -- profile_picture
    CURRENT_TIMESTAMP,  -- create_time (equivalent to GETDATE() in SQLite)
    NULL,               -- last_login
    '+31618643899',     -- phone_number
    'Main Street',      -- street_name
    '123',              -- address_number
    'Amsterdam',        -- city
    '1000AB',           -- postal_code
    'Noord-Holland',    -- province
    'Netherlands',      -- country_of_residence
    'NL123456789',      -- insurance_policy
    'Single'            -- marital_status
);

INSERT INTO patient (
    BSN, 
    allergies, 
    medical_history, 
    blood_type, 
    height, 
    weight, 
    current_medications, 
    smoking_status, 
    alcohol_consumption, 
    drug_consumption, 
    exercise_routine, 
    primary_physician, 
    date_of_registration, 
    family_history
) VALUES (
    123456789,         -- BSN (must match the user BSN)
    'Peanuts',         -- allergies
    'No significant medical history.', -- medical_history
    'O+',              -- blood_type
    180,               -- height in cm
    75.00,             -- weight in kg
    'None',            -- current_medications
    'Non-Smoker',      -- smoking_status
    'Occasional',      -- alcohol_consumption
    'None',            -- drug_consumption
    'Regular exercise', -- exercise_routine
    987654321,         -- primary_physician (null if no doctor assigned yet)
    CURRENT_TIMESTAMP, -- date_of_registration
    'No family history of major illnesses.' -- family_history
);

INSERT INTO medication (
    name, 
    scientific_name, 
    type, 
    brand, 
    dosage, 
    amount
) VALUES (
    'Ibuprofen',               -- name of the medication
    'Ibuprofen',               -- scientific name
    'Analgesic',              -- type (e.g., Analgesic, Antibiotic, etc.)
    'Advil',                   -- brand
    '200mg',                   -- dosage
    100                        -- amount (number of units)
);

INSERT INTO prescription (
    patient_BSN, 
    medical_professional_BSN, 
    medication, 
    frequency, 
    duration, 
    date_of_issue, 
    pharmacy_information, 
    start_traject, 
    end_traject
) VALUES (
    123456789,          -- patient_BSN
    987654321,          -- medical_professional_BSN (replace with a valid BSN from your medical_professional table)
    1,                  -- medication (replace with a valid medication_id from your medication table)
    'Twice a day',      -- frequency
    '10 days',          -- duration
    CURRENT_TIMESTAMP,  -- date_of_issue
    'Local Pharmacy',   -- pharmacy_information
    CURRENT_TIMESTAMP,  -- start_traject (set to the current date)
    DATE('now', '+10 days') -- end_traject (optional, adding 10 days from current date)
);


INSERT INTO medication (
    name, 
    scientific_name, 
    type, 
    brand, 
    dosage, 
    amount
) VALUES 
    ('Paracetamol', 'Acetaminophen', 'Analgesic', 'Tylenol', '500mg', 150),          -- Another analgesic
    ('Amoxicillin', 'Amoxicillin', 'Antibiotic', 'Amoxil', '500mg', 50),            -- Antibiotic
    ('Metformin', 'Metformin Hydrochloride', 'Antidiabetic', 'Glucophage', '850mg', 120),  -- For diabetes
    ('Atorvastatin', 'Atorvastatin', 'Statin', 'Lipitor', '10mg', 100),             -- For cholesterol
    ('Lisinopril', 'Lisinopril', 'Antihypertensive', 'Zestril', '20mg', 200);       -- For blood pressure

-- Insert prescriptions
INSERT INTO prescription (
    patient_BSN, 
    medical_professional_BSN, 
    medication, 
    frequency, 
    duration, 
    date_of_issue, 
    pharmacy_information, 
    start_traject, 
    end_traject
) VALUES 
    (123456789, 987654321, 2, 'Once a day', '7 days', '2024-10-18 00:00:00', 'Local Pharmacy', '2024-10-18 00:00:00', '2024-10-25 00:00:00'),
    (123456789, 987654321, 3, 'Three times a day', '14 days', '2024-10-18 00:00:00', 'Central Pharmacy', '2024-10-18 00:00:00', '2024-11-01 00:00:00'),
    (123456789, 987654321, 4, 'Once daily', '30 days', '2024-10-18 00:00:00', 'Local Pharmacy', '2024-10-18 00:00:00', '2024-11-17 00:00:00'), 
    (123456789, 987654321, 5, 'Once daily', '60 days', '2024-10-18 00:00:00', 'City Pharmacy', '2024-10-18 00:00:00', '2024-12-17 00:00:00'),
    (123456789, 987654321, 6, 'Once in the morning', '90 days', '2024-10-18 00:00:00', 'Downtown Pharmacy', '2024-10-18 00:00:00', '2025-01-16 00:00:00');

-- Insert passwords
INSERT INTO passwords (
    user_id, 
    password
) VALUES
    (987654321,'$2b$12$ET4rt12zBWDNxNni6GYTYOQXRckFIh9atooCGyBZWe85wzdgXAJIK'), -- password: hello123
    (123456789, '$2b$12$ET4rt12zBWDNxNni6GYTYOQXRckFIh9atooCGyBZWe85wzdgXAJIK'); -- password: hello123


INSERT INTO insurance (
    BSN, 
    policy_number, 
    provider_name, 
    coverage_description, 
    start_date, 
    end_date
) VALUES (
    123456789,                     -- Existing user's BSN
    'POL123456789',                -- Unique policy number
    'HealthNet',                   -- Insurance provider name
    'Full coverage including dental and vision', -- Description of coverage
    DATE('now'),                   -- Policy start date (current date in SQLite)
    DATE('now', '+1 year')         -- Policy end date, 1 year from start date
);
