// auth.js

// Checks if the user is authenticated
function isAuthenticated() {
    // Add logic to check user authentication
    // This could be a check against a token or session
    return !!localStorage.getItem('userToken');
}

// Redirects to the SignIn page if not authenticated
function checkAuthentication() {
    if (!isAuthenticated()) {
        const currentPath = window.location.pathname;
        window.location.href = `/SignIn?redirect=${encodeURIComponent(currentPath)}`;
    }
}

// Handles signout events
function signOut() {
    // Optionally clear user's session or token
    localStorage.removeItem('userToken');
    // Reload the current page and redirect to home
    window.location.href = '/';
}

// Event listener for signout event
document.addEventListener('signout', () => {
    signOut();
    // After signout, redirect to home and back to the original route
    const currentPath = window.location.pathname;
    setTimeout(() => {
        window.location.replace('/home');
        setTimeout(() => {
            window.location.replace(currentPath);
        }, 100);
    }, 100);
});

// Check authentication on page load
checkAuthentication();
