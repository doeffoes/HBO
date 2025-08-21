from uuid import uuid4
from datetime import timedelta, date
from datetime import datetime


def create_session_id() -> str:
    return str(uuid4())


def create_session_date() -> datetime:
    return datetime.combine(date.today() + timedelta(days=5), datetime.min.time())
