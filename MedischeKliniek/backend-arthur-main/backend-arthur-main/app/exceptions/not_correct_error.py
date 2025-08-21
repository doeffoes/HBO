class NotCorrectError(Exception):
    def __init__(self, message: str) -> None:
        self.message = message
        super().__init__(self.message)


class PasswordNotCorrectError(NotCorrectError):
    def __init__(self) -> None:
        super().__init__("passwords does not match.")


class JwtNotCorrectError(NotCorrectError):
    def __init__(self) -> None:
        super().__init__("JWT does not match.")


class SessionNotCreationCorrectError(NotCorrectError):
    def __init__(self) -> None:
        super().__init__("session creation failed.")
