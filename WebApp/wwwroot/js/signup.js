// signup.js

// Function to handle form submission
function handleSignUp(event) {
    event.preventDefault(); // Prevent default form submission
    const submitButton = document.getElementById('signup-submit');
    submitButton.disabled = true; // Disable submit button
    submitButton.innerText = 'Loading...'; // Set loading state

    // Collect form data
    const formData = new FormData(event.target);

    // Send data to PostSignUp action using AJAX
    fetch('/PostSignUp', {
        method: 'POST',
        body: formData,
    })
    .then(response => response.json())
    .then(data => {
        if (data.success) {
            // Redirect to home page on success
            window.location.href = '/home';
        } else if (data.errors) {
            // Display validation errors
            displayErrors(data.errors);
        } else {
            // Generic server error message
            displayError('An error occurred. Please try again later.');
        }
    })
    .catch(error => {
        // Handle fetch error
        displayError('An error occurred. Please try again later.');
    })
    .finally(() => {
        submitButton.disabled = false; // Re-enable submit button
        submitButton.innerText = 'Sign Up'; // Reset button text
    });
}

// Function to populate the form with predefined email and generate a display name
function populateForm() {
    document.getElementById('email').value = 'example@example.com';
    document.getElementById('display-name').value = 'Example User';
}

// Attach event listeners
document.getElementById('signup-form').addEventListener('submit', handleSignUp);
document.getElementById('populate-button').addEventListener('click', populateForm);

// Function to display validation errors
function displayErrors(errors) {
    const errorList = document.getElementById('error-list');
    errorList.innerHTML = ''; // Clear previous errors
    errors.forEach(error => {
        const li = document.createElement('li');
        li.textContent = error;
        errorList.appendChild(li);
    });
}

// Function to display a generic error message
function displayError(message) {
    const errorList = document.getElementById('error-list');
    errorList.innerHTML = ''; // Clear previous errors
    const li = document.createElement('li');
    li.textContent = message;
    errorList.appendChild(li);
}
