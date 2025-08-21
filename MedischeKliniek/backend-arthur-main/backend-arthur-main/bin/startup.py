import subprocess

result = subprocess.run(["poetry", "run", "uvicorn", "app.main:app", "--reload", "--port", "5211"])

exit(result.returncode)
