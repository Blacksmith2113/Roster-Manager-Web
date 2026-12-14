// Image upload preview for the Create and Edit unit pages.
document.addEventListener("DOMContentLoaded", function () {
    const fileInput = document.getElementById('customFile');
    const removeBtn = document.getElementById('removeBtn');
    const preview = document.getElementById('imagePreview');
    const icon = document.getElementById('uploadIcon');
    // Hidden field on the Edit page; tells the server to delete the saved picture.
    const removeImage = document.getElementById('removeImage');

    if (fileInput) {
        fileInput.addEventListener('change', function (event) {
            const file = event.target.files[0];
            if (!file) {
                return;
            }

            const reader = new FileReader();
            reader.onload = function (e) {
                if (preview) {
                    preview.src = e.target.result;
                    preview.style.display = 'block';
                }
                if (icon) {
                    icon.style.display = 'none';
                }
            };
            reader.readAsDataURL(file);

            if (removeImage) {
                removeImage.value = 'false';
            }
        });
    }

    if (removeBtn && fileInput) {
        removeBtn.addEventListener('click', function () {
            fileInput.value = "";

            if (preview) {
                preview.src = "#";
                preview.style.display = 'none';
            }
            if (icon) {
                icon.style.display = 'block';
            }
            if (removeImage) {
                removeImage.value = 'true';
            }
        });
    }
});
