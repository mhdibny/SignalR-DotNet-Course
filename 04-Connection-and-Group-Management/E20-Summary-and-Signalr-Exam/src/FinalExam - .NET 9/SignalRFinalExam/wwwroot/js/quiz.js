const connection = new signalR.HubConnectionBuilder()
    .withUrl("/quizHub")
    .build();

const startSection = document.getElementById("startSection");
const quizSection = document.getElementById("quizSection");
const resultSection = document.getElementById("resultSection");
const challengeSection = document.getElementById("challengeSection");

const startButton = document.getElementById("startButton");
const submitButton = document.getElementById("submitButton");
const nextButton = document.getElementById("nextButton");
const finishButton = document.getElementById("finishButton");

const questionNumber = document.getElementById("questionNumber");
const totalQuestions = document.getElementById("totalQuestions");
const questionCategory = document.getElementById("questionCategory");
const questionText = document.getElementById("questionText");
const optionsContainer = document.getElementById("optionsContainer");
const progressBar = document.getElementById("progressBar");
const scoreCounter = document.getElementById("scoreCounter");

const feedbackBox = document.getElementById("feedbackBox");
const feedbackTitle = document.getElementById("feedbackTitle");
const correctAnswerText = document.getElementById("correctAnswerText");
const explanationText = document.getElementById("explanationText");

const connectionStatus = document.getElementById("connectionStatus");
const errorMessage = document.getElementById("errorMessage");

const challengeCounter = document.getElementById("challengeCounter");
const challengeProgressBar = document.getElementById("challengeProgressBar");
const challengeCurrentContainer = document.getElementById("challengeCurrentContainer");
const challengePreviousButton = document.getElementById("challengePreviousButton");
const challengeNextButton = document.getElementById("challengeNextButton");
const showAllChallengesButton = document.getElementById("showAllChallengesButton");
const allChallengesSection = document.getElementById("allChallengesSection");
const challengesContainer = document.getElementById("challengesContainer");

let sessionId = null;
let currentQuestion = null;
let selectedOptionId = null;
let currentQuestionNumber = 0;
let correctAnswers = 0;
let answeredQuestions = 0;
let isAnswerSubmitted = false;

let challengeItems = [];
let currentChallengeIndex = 0;

function toEnglishDigits(value) {
    return String(value).replace(/[۰-۹٠-٩]/g, digit => {
        const persianDigits = "۰۱۲۳۴۵۶۷۸۹";
        const arabicDigits = "٠١٢٣٤٥٦٧٨٩";

        if (persianDigits.includes(digit)) {
            return String(persianDigits.indexOf(digit));
        }

        return String(arabicDigits.indexOf(digit));
    });
}

function formatNumber(value, maximumFractionDigits = 0) {
    return Number(value).toLocaleString("en-US", {
        maximumFractionDigits
    });
}

function createEl(tag, className, text) {
    const el = document.createElement(tag);
    if (className) el.className = className;
    if (text !== undefined && text !== null) el.textContent = toEnglishDigits(text);
    return el;
}

function setupReveal() {
    const items = document.querySelectorAll("[data-reveal]");

    if (!("IntersectionObserver" in window)) {
        items.forEach(item => item.classList.add("is-visible"));
        return;
    }

    const observer = new IntersectionObserver(entries => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add("is-visible");
                observer.unobserve(entry.target);
            }
        });
    }, {
        threshold: 0.05,
        rootMargin: "0px 0px -5% 0px"
    });

    items.forEach((item, i) => {
        item.style.transitionDelay = `${Math.min(i * 80, 320)}ms`;
        observer.observe(item);
    });
}

function animateIn(el) {
    el.classList.remove("section-enter");
    void el.offsetWidth;
    el.classList.add("section-enter");
}

function showSection(section) {
    [startSection, quizSection, resultSection, challengeSection].forEach(s => {
        s.classList.add("hidden");
    });

    section.classList.remove("hidden");
    animateIn(section);

    if (document.activeElement && document.activeElement !== document.body && !section.contains(document.activeElement)) {
        document.activeElement.blur();
    }

    requestAnimationFrame(() => {
        section.scrollIntoView({ behavior: "smooth", block: "start" });
    });
}

function showError(message) {
    errorMessage.textContent = toEnglishDigits(message);
    errorMessage.classList.remove("hidden");
    animateIn(errorMessage);
}

function clearError() {
    errorMessage.textContent = "";
    errorMessage.classList.add("hidden");
}

function setStatus(message, isConnected) {
    connectionStatus.replaceChildren();

    const dot = createEl("span", `status-dot${isConnected ? " status-dot-live" : ""}`);
    const text = createEl("span", "status-text", message);

    connectionStatus.append(dot, text);
    connectionStatus.classList.toggle("connected", isConnected);
}

async function startConnection() {
    if (connection.state === signalR.HubConnectionState.Connected) return;

    await connection.start();
    setStatus("اتصال برقرار است", true);
}

connection.onreconnecting(() => setStatus("ارتباط در حال بازیابی است", false));

connection.onclose(() => {
    setStatus("ارتباط قطع شد", false);
    showError("ارتباط با سرور قطع شد. برای ادامه آزمون باید دوباره آن را شروع کنید.");
});

startButton.addEventListener("click", async () => {
    clearError();
    startButton.disabled = true;

    try {
        await startConnection();

        const response = await connection.invoke("StartQuiz");

        sessionId = response.sessionId;
        currentQuestionNumber = response.currentQuestionNumber;
        correctAnswers = 0;
        answeredQuestions = 0;

        totalQuestions.textContent = formatNumber(response.totalQuestions);
        scoreCounter.textContent = `پاسخ صحیح: ${formatNumber(0)}`;

        showSection(quizSection);
        renderQuestion(response.question);
        updateProgress();
    } catch (error) {
        showError(error.message);
        startButton.disabled = false;
    }
});

function renderQuestion(question) {
    currentQuestion = question;
    selectedOptionId = null;
    isAnswerSubmitted = false;

    questionNumber.textContent = formatNumber(currentQuestionNumber);
    questionCategory.textContent = question.category;
    questionText.textContent = question.text;

    optionsContainer.replaceChildren();
    animateIn(questionText);

    feedbackBox.classList.add("hidden");
    feedbackBox.classList.remove("correct-feedback", "wrong-feedback");

    submitButton.classList.remove("hidden");
    submitButton.disabled = true;

    nextButton.classList.add("hidden");
    nextButton.disabled = false;

    finishButton.classList.add("hidden");
    finishButton.disabled = false;

    question.options.forEach((option, index) => {
        const label = createEl("label", "option");

        const radio = document.createElement("input");
        radio.type = "radio";
        radio.name = "quizOption";
        radio.value = option.id;

        const indicator = createEl("span", "option-radio");
        const letter = createEl("span", "option-letter", String.fromCharCode(65 + index));
        letter.setAttribute("dir", "ltr");
        const text = createEl("span", "option-text", option.text);

        radio.addEventListener("change", () => {
            if (isAnswerSubmitted) return;

            selectedOptionId = option.id;
            submitButton.disabled = false;

            optionsContainer.querySelectorAll(".option").forEach(el => {
                el.classList.remove("selected");
            });

            label.classList.add("selected");
        });

        label.append(radio, indicator, letter, text);
        optionsContainer.appendChild(label);
    });

    updateProgress();
}

function updateProgress() {
    const total = Number(toEnglishDigits(totalQuestions.textContent));
    const percentage = total > 0 ? (currentQuestionNumber / total) * 100 : 0;
    progressBar.style.width = `${percentage}%`;
}

submitButton.addEventListener("click", async () => {
    if (!selectedOptionId || isAnswerSubmitted) return;

    clearError();
    submitButton.disabled = true;

    try {
        const feedback = await connection.invoke("SubmitAnswer", {
            sessionId,
            questionId: currentQuestion.id,
            selectedOptionId
        });

        isAnswerSubmitted = true;
        answeredQuestions = feedback.answeredQuestions;
        correctAnswers = feedback.correctAnswers;

        renderFeedback(feedback);
    } catch (error) {
        showError(error.message);
        submitButton.disabled = false;
    }
});

function renderFeedback(feedback) {
    feedbackBox.classList.remove("hidden");
    feedbackBox.classList.toggle("correct-feedback", feedback.isCorrect);
    feedbackBox.classList.toggle("wrong-feedback", !feedback.isCorrect);

    feedbackTitle.textContent = toEnglishDigits(feedback.message);
    correctAnswerText.textContent = toEnglishDigits(`پاسخ صحیح: ${feedback.correctOptionText}`);
    explanationText.textContent = toEnglishDigits(feedback.explanation);

    optionsContainer.querySelectorAll(".option").forEach(el => {
        const radio = el.querySelector("input");
        radio.disabled = true;

        if (radio.value === feedback.correctOptionId) {
            el.classList.add("correct-option");
        }

        if (radio.value === selectedOptionId && !feedback.isCorrect) {
            el.classList.add("wrong-option");
        }
    });

    scoreCounter.textContent = `پاسخ صحیح: ${formatNumber(feedback.correctAnswers)}`;
    submitButton.classList.add("hidden");

    if (feedback.hasNextQuestion) {
        nextButton.classList.remove("hidden");
    } else {
        finishButton.classList.remove("hidden");
    }

    animateIn(feedbackBox);
}

nextButton.addEventListener("click", async () => {
    clearError();
    nextButton.disabled = true;

    try {
        const response = await connection.invoke("NextQuestion", sessionId);

        if (response.isCompleted) {
            await finishQuiz();
            return;
        }

        currentQuestionNumber = response.currentQuestionNumber;
        renderQuestion(response.question);
    } catch (error) {
        showError(error.message);
        nextButton.disabled = false;
    }
});

finishButton.addEventListener("click", finishQuiz);

async function finishQuiz() {
    clearError();
    finishButton.disabled = true;

    try {
        const result = await connection.invoke("FinishQuiz", sessionId);
        renderResult(result);

        const challenges = await connection.invoke("GetChallenges", sessionId);
        renderChallenges(challenges);
    } catch (error) {
        showError(error.message);
        finishButton.disabled = false;
    }
}

function renderResult(result) {
    document.getElementById("percentageResult").textContent =
        `${formatNumber(result.percentage, 1)}%`;
    document.getElementById("correctResult").textContent =
        formatNumber(result.correctAnswers);
    document.getElementById("wrongResult").textContent =
        formatNumber(result.wrongAnswers);
    document.getElementById("durationResult").textContent =
        formatDuration(result.durationInSeconds);

    renderReview(result.review);
    showSection(resultSection);
}

function formatDuration(seconds) {
    const minutes = Math.floor(seconds / 60);
    const remaining = Math.floor(seconds % 60);
    return `${formatNumber(minutes)} دقیقه و ${formatNumber(remaining)} ثانیه`;
}

function renderReview(review) {
    const container = document.getElementById("reviewContainer");
    container.replaceChildren();

    review.forEach((item, index) => {
        const card = createEl("article", "review-card");

        const head = createEl("div", "review-card-head");

        const title = createEl("h4", "", `Q${String(index + 1).padStart(2, "0")}`);
        title.setAttribute("dir", "ltr");

        const badge = createEl(
            "span",
            item.isCorrect ? "review-badge correct" : "review-badge wrong",
            item.isCorrect ? "صحیح" : "اشتباه"
        );

        head.append(title, badge);

        const question = createEl("p", "review-question", item.questionText);

        const selectedLine = createEl("p", "review-line");
        selectedLine.append(
            document.createTextNode("پاسخ شما: "),
            document.createTextNode(toEnglishDigits(item.selectedOptionText))
        );

        const correctLine = createEl("p", "review-line correct");
        const correctStrong = createEl("strong", "", toEnglishDigits(item.correctOptionText));
        correctLine.append(document.createTextNode("پاسخ صحیح: "), correctStrong);

        const explain = createEl("p", "review-explain", `توضیح: ${item.explanation}`);

        card.append(head, question, selectedLine, correctLine, explain);
        container.appendChild(card);
    });
}

function renderChallenges(challenges) {
    challengeItems = Array.isArray(challenges) ? challenges : [];
    currentChallengeIndex = 0;

    challengesContainer.replaceChildren();
    allChallengesSection.classList.add("hidden");

    renderCurrentChallenge();

    challengeSection.classList.remove("hidden");
    animateIn(challengeSection);

    requestAnimationFrame(() => {
        challengeSection.scrollIntoView({ behavior: "smooth", block: "start" });
    });
}

function createChallengeCard(challenge, index, expanded = false) {
    const card = document.createElement("article");
    card.className = expanded
        ? "challenge-card challenge-card--expanded"
        : "challenge-card";

    const head = document.createElement("div");
    head.className = "challenge-card-head";

    const badge = createEl("span", "challenge-card-badge", String(index + 1).padStart(2, "0"));
    badge.setAttribute("dir", "ltr");

    const label = createEl("span", "challenge-card-label", "Challenge");
    label.setAttribute("dir", "ltr");

    head.append(badge, label);

    const title = document.createElement("h4");
    title.className = "challenge-card-title";
    title.setAttribute("dir", "ltr");
    title.textContent = challenge.title;

    const question = document.createElement("p");
    question.className = "challenge-card-question";
    question.textContent = challenge.question;

    const hint = document.createElement("div");
    hint.className = "challenge-card-hint";

    const hintLabel = createEl("span", "challenge-card-hint-label", "Hint");
    hintLabel.setAttribute("dir", "ltr");

    const hintText = document.createElement("p");
    hintText.className = "challenge-card-hint-text";
    hintText.textContent = challenge.hint;

    hint.append(hintLabel, hintText);

    const topics = document.createElement("div");
    topics.className = "challenge-card-topics";
    (challenge.topics || []).forEach(topic => {
        const chip = createEl("span", "challenge-card-topic", topic);
        chip.setAttribute("dir", "ltr");
        topics.appendChild(chip);
    });

    card.append(head, title, question, hint, topics);
    return card;
}

function renderCurrentChallenge() {
    const challenge = challengeItems[currentChallengeIndex];
    if (!challenge) return;

    challengeCurrentContainer.replaceChildren(
        createChallengeCard(challenge, currentChallengeIndex)
    );

    const current = currentChallengeIndex + 1;
    const total = challengeItems.length;

    challengeCounter.textContent =
        `${String(current).padStart(2, "0")} / ${String(total).padStart(2, "0")}`;

    challengeProgressBar.style.width = `${(current / total) * 100}%`;
    challengePreviousButton.disabled = currentChallengeIndex === 0;

    const isLast = currentChallengeIndex === total - 1;
    challengeNextButton.classList.toggle("hidden", isLast);
    showAllChallengesButton.classList.toggle("hidden", !isLast);
}

challengePreviousButton.addEventListener("click", () => {
    if (currentChallengeIndex === 0) return;
    currentChallengeIndex--;
    renderCurrentChallenge();
});

challengeNextButton.addEventListener("click", () => {
    if (currentChallengeIndex >= challengeItems.length - 1) return;
    currentChallengeIndex++;
    renderCurrentChallenge();
});

showAllChallengesButton.addEventListener("click", () => {
    challengesContainer.replaceChildren();

    challengeItems.forEach((challenge, index) => {
        challengesContainer.appendChild(
            createChallengeCard(challenge, index, true)
        );
    });

    allChallengesSection.classList.remove("hidden");
    animateIn(allChallengesSection);

    requestAnimationFrame(() => {
        allChallengesSection.scrollIntoView({ behavior: "smooth", block: "start" });
    });

    showAllChallengesButton.classList.add("hidden");
});

function isVisible(el) {
    if (!el || !el.isConnected) return false;
    const rect = el.getBoundingClientRect();
    return rect.width > 0 || rect.height > 0;
}

function handleQuizKeydown(event) {
    if (event.ctrlKey || event.metaKey || event.altKey) return;
    if (quizSection.classList.contains("hidden")) return;

    const target = event.target;
    const isInteractive = target
        && typeof target.matches === "function"
        && target.matches("button, a, input, textarea, select, [tabindex]");

    if (isInteractive && !quizSection.contains(target) && isVisible(target)) {
        return;
    }

    if (event.key === "Enter") {
        if (!isAnswerSubmitted) {
            if (selectedOptionId && !submitButton.classList.contains("hidden") && !submitButton.disabled) {
                event.preventDefault();
                submitButton.click();
            }
            return;
        }

        if (!nextButton.classList.contains("hidden") && !nextButton.disabled) {
            event.preventDefault();
            nextButton.click();
            return;
        }

        if (!finishButton.classList.contains("hidden") && !finishButton.disabled) {
            event.preventDefault();
            finishButton.click();
        }

        return;
    }

    if (isAnswerSubmitted) return;

    const normalized = toEnglishDigits(event.key).toLowerCase();

    if (normalized.length !== 1) return;

    let index = -1;

    if (normalized >= "1" && normalized <= "9") {
        index = parseInt(normalized, 10) - 1;
    } else if (normalized >= "a" && normalized <= "z") {
        index = normalized.charCodeAt(0) - 97;
    }

    if (index < 0) return;

    const options = optionsContainer.querySelectorAll(".option");
    if (index >= options.length) return;

    event.preventDefault();
    options[index].click();
}

document.addEventListener("keydown", handleQuizKeydown);

setupReveal();