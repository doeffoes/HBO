import subprocess

subprocess.run(["poetry", "run", "ruff", "check", "--fix"])
