class AlreadyExistsError(Exception):
    def __init__(self, message: str) -> None:
        self.message = message
        super().__init__(self.message)


class UserBsnAlreadyExistsError(AlreadyExistsError):
    def __init__(self) -> None:
        super().__init__("The user with the provided BSN already exists.")


class PasswordAlreadyExistsError(AlreadyExistsError):
    def __init__(self) -> None:
        super().__init__("The password for the provided user BSN already exists.")


class UsernameAlreadyExistsError(AlreadyExistsError):
    def __init__(self) -> None:
        super().__init__("The username for the provided user BSN already exists.")


class SessionExistsError(AlreadyExistsError):
    def __init__(self) -> None:
        super().__init__("The BSN for the provided session already exists.")
