import os
import zipfile


def zip_parent_folder_to_grandparent():
    current_folder = os.path.dirname(os.path.abspath(__file__))
    parent_folder = os.path.dirname(current_folder)
    grandparent_folder = os.path.dirname(parent_folder)

    parent_folder_name = os.path.basename(parent_folder)
    output_zip_file = os.path.join(grandparent_folder, f"{parent_folder_name}.zip")

    try:
        with zipfile.ZipFile(output_zip_file, "w", zipfile.ZIP_DEFLATED) as zip_file:
            for root, dirs, files in os.walk(parent_folder):
                dirs[:] = [d for d in dirs if d not in {".venv", "__pycache__", ".ruff_cache"}]

                for file in files:
                    file_path = os.path.join(root, file)
                    zip_file.write(file_path, os.path.relpath(file_path, parent_folder))

        print(f"Folder '{parent_folder_name}' zipped successfully into '{output_zip_file}'")

    except PermissionError:
        print(f"Permission denied: Unable to write to '{output_zip_file}'. Check your permissions.")
    except Exception as e:
        print(f"An error occurred: {e}")


zip_parent_folder_to_grandparent()
