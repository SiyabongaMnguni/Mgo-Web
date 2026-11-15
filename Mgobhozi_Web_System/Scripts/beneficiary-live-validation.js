
(function () {
    "use strict";

    const fields = [
        "FirstName",
        "LastName",
        "IDNumber",
        "DateOfBirth",
        "Gender",
        "RelationshipToMember",
        "PhoneNumber",
        "AlternativePhoneNumber",
        "EmailAddress",
        "ResidentialAddress"
    ];

    function getFieldName(element) {
        if (!element || !element.id ||
            !element.closest(".beneficiary-block")) {
            return null;
        }

        return fields.find(name =>
            element.id === name ||
            element.id.endsWith("_" + name)
        ) || null;
    }

    function findField(block, name) {
        return Array.from(
            block.querySelectorAll("input[id], select[id]")
        ).find(el => getFieldName(el) === name);
    }

    function validateName(value, label) {
        value = value.trim();

        if (!value) return label + " is required.";

        if (value.length < 2)
            return label + " must be at least 2 characters.";

        if (value.length > 50)
            return label + " cannot exceed 50 characters.";

        if (!/^[\p{L}\s'-]+$/u.test(value))
            return label + " may only contain letters, spaces, hyphens and apostrophes.";

        return "";
    }

    function validatePhone(value, required) {
        if (!value.trim()) {
            return required ? "Phone number is required." : "";
        }

        const phone = value.replace(/[\s-]/g, "");

        if (!/^\d{10}$/.test(phone))
            return "Phone number must contain exactly 10 digits.";

        if (!phone.startsWith("0") || phone.startsWith("00"))
            return "Phone number must start with a valid 0 prefix.";

        if (/^(\d)\1{9}$/.test(phone))
            return "Phone number cannot contain the same digit throughout.";

        if (phone === "0123456789" ||
            phone === "0987654321")
            return "Please enter a valid phone number.";

        return "";
    }

    function luhnCheck(id) {
        let total = 0;

        for (let i = 0; i < id.length; i++) {
            let digit = Number(id[i]);

            if (i % 2 === 1) {
                digit *= 2;
                if (digit > 9) digit -= 9;
            }

            total += digit;
        }

        return total % 10 === 0;
    }

    function getIdBirthDate(id) {
        const yy = Number(id.substring(0, 2));
        const mm = Number(id.substring(2, 4));
        const dd = Number(id.substring(4, 6));

        const today = new Date();
        const year = yy <= today.getFullYear() % 100
            ? 2000 + yy
            : 1900 + yy;

        const date = new Date(year, mm - 1, dd);

        if (date.getFullYear() !== year ||
            date.getMonth() !== mm - 1 ||
            date.getDate() !== dd) {
            return null;
        }

        return date;
    }

    function validateID(value, block) {
        const id = value.trim();

        if (!id)
            return "ID number is required.";

        if (!/^\d{13}$/.test(id))
            return "ID number must contain exactly 13 digits.";

        const birthDate = getIdBirthDate(id);

        if (!birthDate)
            return "ID number contains an invalid date of birth.";

        const today = new Date();

        if (birthDate > today)
            return "Date of birth cannot be in the future.";

        if (!luhnCheck(id))
            return "Invalid South African ID number.";

        let age = today.getFullYear() -
            birthDate.getFullYear();

        if (today.getMonth() < birthDate.getMonth() ||
            (today.getMonth() === birthDate.getMonth() &&
                today.getDate() < birthDate.getDate())) {
            age--;
        }

        if (age >= 75)
            return "Registration is not permitted at age 75 or above.";

        const genderField = findField(block, "Gender");

        if (genderField && genderField.value &&
            genderField.value !== "Other") {

            const genderSequence = Number(id.substring(6, 10));
            const idGender = genderSequence < 5000
                ? "Female"
                : "Male";

            if (genderField.value !== idGender)
                return "Selected gender does not match the ID number.";
        }

        const dobField = findField(block, "DateOfBirth");

        if (dobField && dobField.value) {
            const entered = dobField.value;
            const expected =
                birthDate.getFullYear() + "-" +
                String(birthDate.getMonth() + 1).padStart(2, "0") + "-" +
                String(birthDate.getDate()).padStart(2, "0");

            if (entered !== expected)
                return "Date of birth does not match the ID number.";
        }

        return "";
    }

    function validateDate(value) {
        if (!value)
            return "Date of birth is required.";

        const parts = value.split("-").map(Number);

        if (parts.length !== 3)
            return "Enter a valid date of birth.";

        const date = new Date(parts[0], parts[1] - 1, parts[2]);

        if (date.getFullYear() !== parts[0] ||
            date.getMonth() !== parts[1] - 1 ||
            date.getDate() !== parts[2]) {
            return "Enter a valid date of birth.";
        }

        const today = new Date();
        today.setHours(0, 0, 0, 0);

        if (date > today)
            return "Date of birth cannot be in the future.";

        return "";
    }

    function validateField(element) {
        const name = getFieldName(element);
        const value = (element.value || "").trim();
        const block = element.closest(".beneficiary-block");

        switch (name) {
            case "FirstName":
                return validateName(value, "First name");

            case "LastName":
                return validateName(value, "Last name");

            case "IDNumber":
                return validateID(value, block);

            case "DateOfBirth":
                return validateDate(value);

            case "Gender":
                return value ? "" : "Please select a gender.";

            case "RelationshipToMember":
                return value ? "" : "Please select a relationship.";

            case "PhoneNumber":
                return validatePhone(value, true);

            case "AlternativePhoneNumber":
                return validatePhone(value, false);

            case "EmailAddress":
                if (!value) return "";

                if (value.length > 254)
                    return "Email address is too long.";

                if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value))
                    return "Please enter a valid email address.";

                return "";

            case "ResidentialAddress":
                return value ? "" : "Residential address is required.";

            default:
                return "";
        }
    }

    function showError(element, message) {
        let error = element.nextElementSibling;

        if (!error ||
            !error.classList.contains("beneficiary-field-error")) {

            error = document.createElement("small");
            error.className = "beneficiary-field-error";
            error.setAttribute("aria-live", "polite");

            error.style.display = "block";
            error.style.fontSize = "12px";
            error.style.marginTop = "5px";
            error.style.color = "#dc3545";

            element.insertAdjacentElement("afterend", error);
        }

        error.textContent = message;
        error.hidden = !message;
        error.style.display = message ? "block" : "none";

        if (message) {
            element.style.borderColor = "#dc3545";
            element.setAttribute("aria-invalid", "true");
        } else {
            element.style.removeProperty("border-color");
            element.removeAttribute("aria-invalid");
        }
    }

    function checkField(element) {
        const message = validateField(element);
        showError(element, message);
        return message === "";
    }

    function handleFieldChange(element) {
        const name = getFieldName(element);
        if (!name) return;

        checkField(element);

        // Revalidate the ID when related details change.
        if (name === "Gender" || name === "DateOfBirth") {
            const block = element.closest(".beneficiary-block");
            const idField = findField(block, "IDNumber");

            if (idField && idField.value.trim()) {
                checkField(idField);
            }
        }
    }

    document.addEventListener("input", function (event) {
        if (getFieldName(event.target)) {
            handleFieldChange(event.target);
        }
    });

    document.addEventListener("change", function (event) {
        if (getFieldName(event.target)) {
            handleFieldChange(event.target);
        }
    });

    document.addEventListener("focusout", function (event) {
        if (getFieldName(event.target)) {
            checkField(event.target);
        }
    });

    // Validate every beneficiary before saving or updating.
    window.validateBeneficiariesBeforeSave = function () {
        const inputs = document.querySelectorAll(
            ".beneficiary-block input[id], " +
            ".beneficiary-block select[id]"
        );

        let firstInvalid = null;

        inputs.forEach(function (element) {
            if (!getFieldName(element) || element.disabled) return;

            if (!checkField(element) && !firstInvalid) {
                firstInvalid = element;
            }
        });

        if (firstInvalid) {
            firstInvalid.focus();
            return false;
        }

        return true;
    };
})();
