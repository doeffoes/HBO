import phonenumbers


def validate_phone_number(value: str) -> str:
    try:
        parsed_number = phonenumbers.parse(value, None)

        if not phonenumbers.is_valid_number(parsed_number):
            raise ValueError("Invalid phone number")

        return phonenumbers.format_number(parsed_number, phonenumbers.PhoneNumberFormat.E164)
    except phonenumbers.phonenumberutil.NumberParseException:
        raise ValueError("Invalid phone number")
