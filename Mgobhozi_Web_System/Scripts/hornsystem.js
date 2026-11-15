(function () {
    var launcher = document.getElementById('hornLauncher');
    var panel = document.getElementById('hornPanel');
    var closeBtn = document.getElementById('hornClose');
    var messages = document.getElementById('hornMessages');
    var input = document.getElementById('hornInput');
    var sendBtn = document.getElementById('hornSend');
    var chips = document.getElementById('hornChips');

    // ----- Simple rule-based response engine -----
    // Each rule: array of keywords to match (lowercase), and the reply to send.
    // Order matters: the first matching rule wins, so keep specific rules above general ones.
    var rules = [
        { keywords: ['claim'], reply: "To submit a claim, log in to your account and go to 'Submit a claim' on your dashboard. Our staff will review it and update your claim status." },
        { keywords: ['how to register', 'register', 'sign up', 'join', 'become a member'], reply: "Becoming a member only takes a few minutes. Click 'Become a member' at the top of any page and fill in your details." },
        { keywords: ['login', 'log in', 'password', 'username', 'sign in'], reply: "You can log in using your username and password from the 'Login' link at the top of the page. Staff and members each see only the parts of the system meant for them." },
        { keywords: ['overdue', 'missed', 'late payment', 'arrears', 'outstanding'], reply: "If a premium payment is missed, it will show as overdue on your account. Please make the payment as soon as you can, or contact us on +27 36 448 1130." },
        { keywords: ['payment history', 'statement', 'my payments'], reply: "Your payment history is kept on your account once you are logged in, so you can see what has been paid." },
        { keywords: ['payment', 'pay', 'premium'], reply: "You can make a policy payment once you're logged in, under 'Make a payment'. Need help finding it?" },
        { keywords: ['service', 'services', 'offer', 'what do you do'], reply: "Mgobhozi Funeral Services provides funeral planning and support: funeral arrangements, transportation, coffins and caskets, funeral policies, and event setup such as tents and chairs." },
        { keywords: ['coffin', 'casket'], reply: "We provide coffins and caskets as part of our funeral services. Please contact us or visit a branch to discuss your options." },
        { keywords: ['tent', 'chair', 'equipment', 'hire', 'rent'], reply: "We supply funeral equipment such as tents and chairs. Please contact us to arrange this for your service." },
        { keywords: ['transport', 'hearse', 'vehicle'], reply: "We offer transportation services for funerals, including hearses. Please contact us to arrange this." },
        { keywords: ['where are you', 'weenen', 'branch', 'location', 'address', 'visit'], reply: "We are based in Weenen, KwaZulu-Natal. You can find our branch locations and contact details on our Branches page." },
        { keywords: ['phone', 'contact', 'email'], reply: "You can reach us on +27 36 448 1130, or use the Contact page on this site." },
        { keywords: ['policy', 'policies', 'cover', 'plan', 'family cover', 'extended'], reply: "We offer funeral plans, family cover and extended cover. You can browse them on our Policies page." },
        { keywords: ['person', 'human', 'agent', 'staff', 'call'], reply: "Of course. You can reach our team on +27 36 448 1130 or through the Contact page, or visit your nearest branch." },
        { keywords: ['safe', 'secure', 'privacy', 'personal information', 'data'], reply: "Your personal details are stored securely, and access to the system is restricted by user role." },
        { keywords: ['thank', 'thanks'], reply: "You're welcome. Is there anything else I can help with?" },
        { keywords: ['hi', 'hello', 'hey'], reply: "Hello! I'm HornSystem, Mgobhozi's virtual assistant. How can I help you today?" }
    ];

    var fallback = "I'm not sure I understood that. You can ask me about policies, claims, payments, or branches — or choose 'Talk to a person' below.";

    // Short keywords (3 letters or fewer) must be a whole word.
    // Longer keywords must start at the beginning of a word (so "claim" matches "claims",
    // but "rent" does not match "parents").
    function matches(lower, kw) {
        if (kw.length <= 3) {
            return new RegExp('\\b' + kw + '\\b').test(lower);
        }
        return new RegExp('\\b' + kw).test(lower);
    }

    function findReply(text) {
        var lower = text.toLowerCase();
        for (var i = 0; i < rules.length; i++) {
            for (var j = 0; j < rules[i].keywords.length; j++) {
                if (matches(lower, rules[i].keywords[j])) {
                    return rules[i].reply;
                }
            }
        }
        return null;
    }

    // ----- AI fallback (calls HornChat.ashx on the server) -----
    function askAI(text) {
        if (typeof HORN_CHAT_URL === 'undefined') {
            removeTyping();
            addMessage(fallback, 'bot');
            return;
        }

        var xhr = new XMLHttpRequest();
        xhr.open('POST', HORN_CHAT_URL);
        xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
        xhr.onload = function () {
            removeTyping();
            var reply = fallback;
            try {
                var data = JSON.parse(xhr.responseText);
                if (data.reply) reply = data.reply;
            } catch (e) { }
            addMessage(reply, 'bot');
        };
        xhr.onerror = function () {
            removeTyping();
            addMessage(fallback, 'bot');
        };
        xhr.send('message=' + encodeURIComponent(text));
    }

    function addMessage(text, who) {
        var bubble = document.createElement('div');
        bubble.className = 'horn-msg ' + who;
        bubble.textContent = text;
        messages.appendChild(bubble);
        messages.scrollTop = messages.scrollHeight;
    }

    function showTyping() {
        var bubble = document.createElement('div');
        bubble.className = 'horn-msg bot typing';
        bubble.textContent = 'HornSystem is typing…';
        bubble.id = 'hornTyping';
        messages.appendChild(bubble);
        messages.scrollTop = messages.scrollHeight;
    }

    function removeTyping() {
        var typing = document.getElementById('hornTyping');
        if (typing) typing.remove();
    }

    function sendUserMessage(text) {
        if (!text.trim()) return;
        addMessage(text, 'user');
        input.value = '';
        showTyping();

        var ruleReply = findReply(text);
        if (ruleReply) {
            setTimeout(function () {
                removeTyping();
                addMessage(ruleReply, 'bot');
            }, 600);
            return;
        }
        askAI(text);
    }

    // ----- Open / close -----
    launcher.addEventListener('click', function () {
        panel.classList.add('open');
        if (messages.children.length === 0) {
            addMessage("Hi, I'm HornSystem 👋 Ask me about policies, claims, payments, or branches.", 'bot');
        }
        input.focus();
    });

    closeBtn.addEventListener('click', function () {
        panel.classList.remove('open');
    });

    // ----- Send button / Enter key -----
    sendBtn.addEventListener('click', function () {
        sendUserMessage(input.value);
    });

    input.addEventListener('keypress', function (e) {
        if (e.key === 'Enter') {
            e.preventDefault();
            sendUserMessage(input.value);
        }
    });

    // ----- Quick-reply chips -----
    chips.addEventListener('click', function (e) {
        if (e.target.classList.contains('horn-chip')) {
            sendUserMessage(e.target.textContent);
        }
    });
})();