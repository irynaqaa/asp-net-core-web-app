'use strict';

// Function to check if the user is authenticated
function isAuthenticated() {
    // Logic to determine authentication state (this can be replaced with actual logic)
    return sessionStorage.getItem('authToken') !== null;
}

// Function to redirect based on authentication status
function redirectUser() {
    if (!isAuthenticated()) {
        // If not authenticated, redirect to the home page
        window.location.href = '/home.html';
    } else {
        // Optionally, handle redirected actions here
        console.log('User is authenticated');
    }
}

// Event listener for sign-out
document.getElementById('signOutButton').addEventListener('click', function() {
    // Perform sign-out logic (e.g., clear session storage)
    sessionStorage.removeItem('authToken');
    // Redirect after signing out
    redirectUser();
});

// Initial check for user authentication on page load
redirectUser();
