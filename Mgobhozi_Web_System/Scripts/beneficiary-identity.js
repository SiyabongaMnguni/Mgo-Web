
(function () {
    "use strict";

    function luhnValid(value) {
        let sum = 0;
        let doubleDigit = false;

        for (let i = value.length - 1; i >= 0; i--) {
            let digit = Number(value[i]);

            if (doubleDigit) {
                digit *= 2;

                if (digit > 9) {
                    digit -= 9;
                }
            }

            sum += digit;
            doubleDigit = !doubleDigit;
        }

        return sum % 10 === 0;
    }

    function decodeSAID(value) {
        const id = (value || "").trim();

        if (!/^\d{13}$/.test(id)) {
            return {
                valid: false,
                error: "ID number must contain exactly 13 digits."
            };
        }

        if (!luhnValid(id)) {
            return {
                valid: false,
                error: "ID number failed checksum validation."
            };
        }

        const yy = Number(id.substring(0, 2));
        const mm = Number(id.substring(2, 4));
        const dd = Number(id.substring(4, 6));

        const today = new Date();

        const currentYY = today.getFullYear() % 100;

        const year =
            (yy <= currentYY ? 2000 : 1900) + yy;

        const dob = new Date(year, mm - 1, dd);

        if (
            dob.getFullYear() !== year ||
            dob.getMonth() !== mm - 1 ||
            dob.getDate() !== dd
        ) {
            return {
                valid: false,
                error: "ID number contains an invalid date."
            };
        }

        const todayDate = new Date(
            today.getFullYear(),
            today.getMonth(),
            today.getDate()
        );

        if (dob > todayDate) {
            return {
                valid: false,
                error: "Date of birth cannot be in the future."
            };
        }

        const genderDigits =
            Number(id.substring(6, 10));

        const gender =
            genderDigits < 5000 ? "Female" : "Male";

        const birthDate =
            String(year).padStart(4, "0") + "-" +
            String(mm).padStart(2, "0") + "-" +
            String(dd).padStart(2, "0");

        return {
            valid: true,
            birthDate: birthDate,
            gender: gender,
            error: ""
        };
    }

    function getControls(block) {
        return {
            id: block.querySelector(
                '[data-beneficiary-id="true"]'
            ),
            dob: block.querySelector(
                '[data-beneficiary-dob="true"]'
            ),
            gender: block.querySelector(
                '[data-beneficiary-gender="true"]'
            ),
            message: block.querySelector(
                ".beneficiary-validation-message"
            )
        };
    }

    function showMessage(controls, message) {
        if (!controls.message) return;

        controls.message.textContent = message || "";
    }

    function setInvalid(control, invalid) {
        if (!control) return;

        control.setAttribute(
            "aria-invalid",
            invalid ? "true" : "false"
        );
    }

    function validateBlock(block, autoFill) {
        const c = getControls(block);

        if (!c.id || !c.dob || !c.gender) {
            return true;
        }

        const idValue = c.id.value.trim();

        if (!idValue) {
            showMessage(c, "");

            setInvalid(c.id, false);
            setInvalid(c.dob, false);
            setInvalid(c.gender, false);

            return true;
        }

        // Do not display an error while the user is
        // still typing the first 12 digits.
        if (idValue.length < 13) {
            showMessage(c, "");

            setInvalid(c.id, false);
            setInvalid(c.dob, false);
            setInvalid(c.gender, false);

            return true;
        }

        const result = decodeSAID(idValue);

        if (!result.valid) {
            showMessage(c, result.error);
            setInvalid(c.id, true);

            return false;
        }

        setInvalid(c.id, false);

        if (autoFill) {
            c.dob.value = result.birthDate;

            // Use the sex marker encoded by the SA ID
            // as the initial dropdown selection.
            c.gender.value = result.gender;
        }

        if (c.dob.value !== result.birthDate) {
            showMessage(
                c,
                "Date of birth does not match the ID number."
            );

            setInvalid(c.dob, true);
            return false;
        }

        setInvalid(c.dob, false);

        if (
            c.gender.value &&
            c.gender.value !== "Other" &&
            c.gender.value !== result.gender
        ) {
            showMessage(
                c,
                "Selected gender conflicts with the " +
                "marker encoded in the ID number."
            );

            setInvalid(c.gender, true);
            return false;
        }

        setInvalid(c.gender, false);
        showMessage(c, "");

        return true;
    }

    // Event delegation also works with ASP.NET
    // Repeater controls added after a postback.
    document.addEventListener("input", function (event) {
        const field = event.target;

        if (!field.matches(
            '[data-beneficiary-id="true"]'
        )) {
            return;
        }

        const block = field.closest(".beneficiary-block");

        if (!block) return;

        // Remove non-numeric characters.
        field.value = field.value.replace(/\D/g, "")
            .substring(0, 13);

        validateBlock(block, field.value.length === 13);
    });

    document.addEventListener("change", function (event) {
        const field = event.target;

        const relevant =
            field.matches('[data-beneficiary-id="true"]') ||
            field.matches('[data-beneficiary-dob="true"]') ||
            field.matches('[data-beneficiary-gender="true"]');

        if (!relevant) return;

        const block = field.closest(".beneficiary-block");

        if (!block) return;

        validateBlock(
            block,
            field.matches('[data-beneficiary-id="true"]')
        );
    });

    // Expose the helpers for reuse on other forms.
    window.MgobhoziIdentity = {
        decodeSAID: decodeSAID,
        validateBlock: validateBlock
    };
})();
