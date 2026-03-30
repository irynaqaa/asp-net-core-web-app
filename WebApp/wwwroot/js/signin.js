// signin.js

// Function to switch user for quick login
function switchUser(email) {
    // Set the UserName and Password fields
    document.getElementById('UserName').value = email;
    document.getElementById('Password').value = 'predefinedPassword'; // Replace with actual password
}

// Attach event listeners to quick login buttons
const quickLoginButtons = document.querySelectorAll('.quick-login-btn');
quickLoginButtons.forEach(function(button) {
    button.addEventListener('click', function() {
        // Assuming each button has a data-email attribute
        const email = button.getAttribute('data-email');
        switchUser(email);
    });
});

// Submit method to handle the sign-in process
function submitSignIn() {
    const loading = true;
    // Handle loading state and authentication response
    const responseStatus = authenticateUser(); // Placeholder for actual authentication method
    // Set loading to false after handling response
    loading = false;
    // Additional response handling can go here
}

// Placeholder function for authentication process
function authenticateUser() {
    // Logic to authenticate user goes here
    return 'success'; // Mock response
}
