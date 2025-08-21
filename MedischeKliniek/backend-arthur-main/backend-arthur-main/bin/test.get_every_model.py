# import os


# def find_folders_in_folder(folder_path):
#     # List all contents in the directory and filter out folders
#     folders = [f for f in os.listdir(folder_path) if os.path.isdir(os.path.join(folder_path, f))]
#     folders.pop(-1)
#     return folders


# # Example usage
# folder_path = "app"
# folders = find_folders_in_folder(folder_path)
# models = ""

# for folder in folders:
#     with open(os.path.join(f"{folder_path}\\{folder}", "model.py"), "r") as file:
#         model_content = file.read()

#     models += model_content
#     models += "\n\n"

# print(models)
