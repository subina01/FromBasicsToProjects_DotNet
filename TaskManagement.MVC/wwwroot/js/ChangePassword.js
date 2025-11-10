function togglePassword(inputId, button) {
    const input = document.getElementById(inputId);
    const icon = button.querySelector('i');

    if (input.type === 'password') {
        input.type = 'text';
        icon.classList.remove('fa-eye');
        icon.classList.add('fa-eye-slash');
    } else {
        input.type = 'password';
        icon.classList.remove('fa-eye-slash');
        icon.classList.add('fa-eye');
    }
}

// Password strength checker
document.getElementById('newPassword').addEventListener('input', function (e) {
    const password = e.target.value;
    const strengthDiv = document.getElementById('passwordStrength');

    let strength = 0;
    const requirements = {
        length: password.length >= 6,
        uppercase: /[A-Z]/.test(password),
        lowercase: /[a-z]/.test(password),
        number: /[0-9]/.test(password),
        special: /[^A-Za-z0-9]/.test(password)
    };

    // Update requirement indicators
    document.getElementById('req-length').classList.toggle('met', requirements.length);
    document.getElementById('req-uppercase').classList.toggle('met', requirements.uppercase);
    document.getElementById('req-lowercase').classList.toggle('met', requirements.lowercase);
    document.getElementById('req-number').classList.toggle('met', requirements.number);
    document.getElementById('req-special').classList.toggle('met', requirements.special);

    // Calculate strength
    if (requirements.length) strength++;
    if (requirements.uppercase) strength++;
    if (requirements.lowercase) strength++;
    if (requirements.number) strength++;
    if (requirements.special) strength++;

    // Display strength
    strengthDiv.className = 'password-strength';
    if (password.length === 0) {
        strengthDiv.innerHTML = '';
    } else if (strength <= 2) {
        strengthDiv.innerHTML = '<span class="weak">Weak Password</span>';
        strengthDiv.classList.add('weak');
    } else if (strength <= 3) {
        strengthDiv.innerHTML = '<span class="medium">Medium Password</span>';
        strengthDiv.classList.add('medium');
    } else if (strength <= 4) {
        strengthDiv.innerHTML = '<span class="strong">Strong Password</span>';
        strengthDiv.classList.add('strong');
    } else {
        strengthDiv.innerHTML = '<span class="very-strong">Very Strong Password</span>';
        strengthDiv.classList.add('very-strong');
    }
});
