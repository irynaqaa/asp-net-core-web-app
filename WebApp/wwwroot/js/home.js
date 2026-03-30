// Function to update the result property and refresh displayed content
function updateResult(newResult) {
    // Send AJAX request to update the result on the server
    const xhr = new XMLHttpRequest();
    xhr.open('POST', '/update-result', true);
    xhr.setRequestHeader('Content-Type', 'application/json');
    xhr.onreadystatechange = function () {
        if (xhr.readyState === 4 && xhr.status === 200) {
            // Update the content of the <h3 class="result"> element
            const resultElement = document.querySelector('.result');
            if (resultElement) {
                resultElement.textContent = newResult;
            }
        }
    };
    xhr.send(JSON.stringify({ result: newResult }));
}

// Capture button click event
const updateButton = document.getElementById('updateResultBtn');
if (updateButton) {
    updateButton.addEventListener('click', function () {
        const newResult = 'New result value'; // This value should be dynamically determined
        updateResult(newResult);
    });
}
