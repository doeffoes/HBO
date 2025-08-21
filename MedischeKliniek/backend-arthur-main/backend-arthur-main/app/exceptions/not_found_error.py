class NotFoundError(Exception):
    def __init__(self, message: str) -> None:
        self.message = message
        super().__init__(self.message)


class NoMedicationFoundError(NotFoundError):
    def __init__(self) -> None:
        super().__init__("No medications found.")


class NoUserFoundError(NotFoundError):
    def __init__(self) -> None:
        super().__init__("No user found.")


class NoBsnFoundError(NotFoundError):
    def __init__(self) -> None:
        super().__init__("Invalid or missing BSN for the provided SID")


class NoPrescriptionsFoundError(NotFoundError):
    def __init__(self) -> None:
        super().__init__("No prescriptions found for the provided patient BSN")


class NoMedicalProfessionalFoundError(NotFoundError):
    def __init__(self) -> None:
        super().__init__("No medical professional found for the provided BSN")


class NoPasswordFoundError(NotFoundError):
    def __init__(self) -> None:
        super().__init__("No password found for the provided BSN")


class NoSessionFoundError(NotFoundError):
    def __init__(self) -> None:
        super().__init__("No session found for the provided session id")


class NoInsuranceFound(NotFoundError):
    def __init__(self) -> None:
        super().__init__("No insurance found for the provided BSN")
