// helloWorld.js

// Function to handle the greeting functionality
function sendGreeting() {
    // Get the user's name from the input field
    var userName = document.getElementById('userNameInput').value;

    // Prepare the AJAX request
    var xhr = new XMLHttpRequest();
    xhr.open('POST', '/HelloWorld/Hello', true);
    xhr.setRequestHeader('Content-Type', 'application/json;charset=UTF-8');

    // Handle the response
    xhr.onreadystatechange = function () {
        if (xhr.readyState === 4) {
            if (xhr.status === 200) {
                // Successful response
                var greetingMessage = xhr.responseText;
                document.getElementById('greetingDisplay').innerText = greetingMessage;
            } else {
                // Error handling
                document.getElementById('greetingDisplay').innerText = 'Error: Unable to get greeting.';
            }
        }
    };

    // Send the request with the user's name
    xhr.send(JSON.stringify({ name: userName }));
}

// Attach the sendGreeting function to a button click event
document.getElementById('greetButton').addEventListener('click', sendGreeting);
