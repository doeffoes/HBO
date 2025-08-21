import subprocess

subprocess.run(["pip", "install", "poetry", "--break-system-packages"])
subprocess.run(["poetry", "install", "--no-root"])
