import sqlite3
import subprocess
from pathlib import Path
import os


def execute_sql_script(db_path, sql_file_path):
    connection = None
    try:
        connection = sqlite3.connect(db_path)
        cursor = connection.cursor()

        with open(sql_file_path, "r") as sql_file:
            sql_script = sql_file.read()

        cursor.executescript(sql_script)
        connection.commit()
        print(f"Successfully executed {sql_file_path} on {db_path}.")

    except Exception as e:
        print(f"Error occurred: {e}")

    finally:
        if connection:
            connection.close()


if os.name == "nt":
    Path("test.db").touch()
    execute_sql_script("test.db", "./database_setup/sqllite/creation.sql")
    execute_sql_script("test.db", "./database_setup/sqllite/add_prescriptions.sql")

os.environ["ENV_TESTING"] = "True"
result: subprocess.CompletedProcess = subprocess.run(["poetry", "run", "pytest", "-v"])
os.environ["ENV_TESTING"] = "False"
Path("test.db").unlink()
