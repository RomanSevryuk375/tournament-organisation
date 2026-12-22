import { attachLightDismissFallback } from './dialog-utils.js';

const MIN_PARTICIPANTS = 2;
const MAX_PARTICIPANTS = 6;

export function initTeamPicker(root = document) {
    const form = root.querySelector('#createTournamentForm, #editTournamentForm');
    if (!form || form.dataset.teamPickerInit === 'true') return;

    const modalEl = form.querySelector('#teamPickerDialog') ?? root.querySelector('#teamPickerDialog');
    if (!modalEl) return;

    form.dataset.teamPickerInit = 'true';

    const genderSelect = form.querySelector('#Gender');
    const searchInput = modalEl.querySelector('#teamSearchInput');
    const catalogList = modalEl.querySelector('#teamCatalogList');
    const catalogStatus = modalEl.querySelector('#teamCatalogStatus');
    const randomStarsMin = modalEl.querySelector('#randomStarsMin');
    const randomStarsMax = modalEl.querySelector('#randomStarsMax');
    const randomTeamBtn = modalEl.querySelector('#randomTeamBtn');
    const randomTeamError = modalEl.querySelector('#randomTeamError');
    const quickLeagueSelect = modalEl.querySelector('#quickLeagueSelect');
    const quickTeamNameInput = modalEl.querySelector('#quickTeamNameInput');
    const quickStarsSelect = modalEl.querySelector('#quickStarsSelect');
    const quickCreateError = modalEl.querySelector('#quickCreateError');
    const quickCreateSubmitBtn = modalEl.querySelector('#quickCreateSubmitBtn');
    const quickNoLeaguesHint = modalEl.querySelector('#quickNoLeaguesHint');
    const participantsErrorEl = form.querySelector('#createParticipantsError');
    const selectAllCheckbox = form.querySelector('#selectAllParticipants');
    const createSubmitBtn = form.querySelector('#createTournamentSubmitBtn');

    const isCreateForm = form.id === 'createTournamentForm';
    let activeParticipantId = null;

    const setTeamValue = (participantId, teamName) => {
        const input = form.querySelector(`#team_${participantId}`);
        const label = form.querySelector(`#team_label_${participantId}`);
        const clearBtn = form.querySelector(`#clear_team_${participantId}`);

        const normalized = (teamName ?? '').trim();
        if (input) input.value = normalized;
        if (label) {
            label.textContent = normalized || 'Без команды';
            label.classList.toggle('team-cell__text--empty', !normalized);
        }
        if (clearBtn) {
            clearBtn.classList.toggle('d-none', !normalized);
        }
    };

    const syncParticipantRow = (checkbox) => {
        const { value, checked } = checkbox;
        const input = form.querySelector(`#team_${value}`);
        const pickBtn = form.querySelector(`#pick_team_${value}`);
        const clearBtn = form.querySelector(`#clear_team_${value}`);

        if (input) input.disabled = !checked;
        if (pickBtn) pickBtn.disabled = !checked;
        if (clearBtn) clearBtn.disabled = !checked;
    };

    const syncCreateSubmitState = () => {
        if (!isCreateForm) return;
        const all = [...form.querySelectorAll('.participant-checkbox')];
        const checkedCount = all.filter((cb) => cb.checked).length;

        if (createSubmitBtn) {
            createSubmitBtn.disabled = checkedCount < MIN_PARTICIPANTS || checkedCount > MAX_PARTICIPANTS;
        }

        if (selectAllCheckbox) {
            const targetCount = Math.min(all.length, MAX_PARTICIPANTS);
            selectAllCheckbox.checked = targetCount > 0 && checkedCount === targetCount;
            selectAllCheckbox.indeterminate = checkedCount > 0 && checkedCount < targetCount;
        }
    };

    const pickTeam = (teamName) => {
        if (activeParticipantId) {
            setTeamValue(activeParticipantId, teamName);
        }
        modalEl.close();
    };

    const filterTeams = () => {
        const gender = genderSelect?.value ?? '0';
        const query = (searchInput?.value ?? '').trim().toLowerCase();
        const items = [...(catalogList?.querySelectorAll('.team-item') ?? [])];

        let totalInGender = 0;
        let visibleCount = 0;

        for (const item of items) {
            const matchesGender = item.dataset.gender === gender;
            const matchesQuery = !query || (item.dataset.search ?? '').includes(query);
            const isVisible = matchesGender && matchesQuery;

            item.classList.toggle('d-none', !isVisible);
            if (matchesGender) totalInGender++;
            if (isVisible) visibleCount++;
        }

        if (catalogStatus) {
            catalogStatus.textContent = totalInGender === 0
                ? 'В справочнике пока нет команд для этой категории.'
                : visibleCount === 0
                    ? 'По вашему запросу команды не найдены.'
                    : `Найдено команд: ${visibleCount}`;
        }
    };

    const filterLeagues = () => {
        if (!quickLeagueSelect) return;
        const gender = genderSelect?.value ?? '0';
        const options = [...quickLeagueSelect.options];

        for (const option of options) {
            const hidden = option.dataset.gender !== gender;
            option.hidden = hidden;
            option.disabled = hidden;
        }

        const firstAvailable = options.find((option) => !option.disabled);
        quickLeagueSelect.value = firstAvailable?.value ?? '';
        quickLeagueSelect.disabled = !firstAvailable;
        if (quickCreateSubmitBtn) quickCreateSubmitBtn.disabled = !firstAvailable;
        quickNoLeaguesHint?.classList.toggle('d-none', Boolean(firstAvailable));
    };

    const syncStarRange = (changedSelect) => {
        if (!randomStarsMin || !randomStarsMax) return;
        const minVal = Number(randomStarsMin.value);
        const maxVal = Number(randomStarsMax.value);
        if (minVal > maxVal) {
            if (changedSelect === randomStarsMin) {
                randomStarsMax.value = randomStarsMin.value;
            } else {
                randomStarsMin.value = randomStarsMax.value;
            }
        }
        randomTeamError?.classList.add('d-none');
    };

    const pickRandomTeam = () => {
        randomTeamError?.classList.add('d-none');

        const minStars = Number(randomStarsMin?.value ?? 0.5);
        const maxStars = Number(randomStarsMax?.value ?? 5.0);
        const gender = genderSelect?.value ?? '0';
        const query = (searchInput?.value ?? '').trim().toLowerCase();

        const candidates = [...(catalogList?.querySelectorAll('.team-item') ?? [])].filter((item) => {
            const stars = Number(item.dataset.stars);
            const matchesGender = item.dataset.gender === gender;
            const matchesQuery = !query || (item.dataset.search ?? '').includes(query);
            return matchesGender && matchesQuery && stars >= minStars && stars <= maxStars;
        });

        if (candidates.length === 0) {
            if (randomTeamError) {
                randomTeamError.textContent = `Нет команд в диапазоне от ${minStars.toFixed(1)} до ${maxStars.toFixed(1)} ★.`;
                randomTeamError.classList.remove('d-none');
            }
            return;
        }

        const activeInputs = [...form.querySelectorAll('.team-name-input')].filter((input) => !input.disabled);
        const takenByOthers = new Set(
            activeInputs
                .filter((input) => input.id !== `team_${activeParticipantId}`)
                .map((input) => input.value.trim())
                .filter(Boolean)
        );

        const available = candidates.filter((item) => !takenByOthers.has(item.dataset.teamName ?? ''));
        const pool = available.length > 0 ? available : candidates;
        const chosen = pool[Math.floor(Math.random() * pool.length)];

        pickTeam(chosen.dataset.teamName ?? '');
    };

    const createTeamRow = ({ name, countryName, leagueName, stars, gender }) => {
        const row = document.createElement('tr');
        row.className = 'team-item';
        row.dataset.gender = String(gender);
        row.dataset.stars = Number(stars).toFixed(1);
        row.dataset.teamName = name;
        row.dataset.search = `${name} ${countryName} ${leagueName}`.toLowerCase();

        const tdInfo = document.createElement('td');
        const titleEl = Object.assign(document.createElement('div'), {
            className: 'fw-medium',
            textContent: name
        });
        const metaEl = Object.assign(document.createElement('div'), {
            className: 'text-small text-muted',
            textContent: `${countryName} · ${leagueName}`
        });
        tdInfo.append(titleEl, metaEl);

        const tdStars = document.createElement('td');
        tdStars.textContent = `${Number(stars).toFixed(1)} ★`;

        const tdAction = document.createElement('td');
        tdAction.className = 'text-right';
        const selectBtn = Object.assign(document.createElement('button'), {
            type: 'button',
            className: 'btn btn--primary btn--sm js-select-team',
            textContent: 'Выбрать'
        });
        selectBtn.dataset.teamName = name;
        tdAction.append(selectBtn);

        row.append(tdInfo, tdStars, tdAction);
        return row;
    };

    const openPicker = (triggerBtn) => {
        activeParticipantId = triggerBtn.dataset.participantId ?? null;
        const badge = modalEl.querySelector('#teamPickerGenderBadge');
        if (badge) badge.textContent = genderSelect?.selectedOptions[0]?.text ?? '';

        const label = modalEl.querySelector('#teamPickerParticipantLabel');
        if (label) label.textContent = `Участник: ${triggerBtn.dataset.participantName ?? ''}`;

        if (searchInput) searchInput.value = '';
        randomTeamError?.classList.add('d-none');
        quickCreateError?.classList.add('d-none');

        const details = modalEl.querySelector('#quickCreateDetails');
        if (details) details.open = false;

        filterLeagues();
        filterTeams();
        modalEl.showModal();
        searchInput?.focus();
    };

    const handleQuickCreate = async () => {
        if (!quickLeagueSelect || !quickTeamNameInput || !quickStarsSelect) return;

        quickCreateError?.classList.add('d-none');
        const teamName = quickTeamNameInput.value.trim();
        if (!teamName) {
            if (quickCreateError) {
                quickCreateError.textContent = 'Введите название команды.';
                quickCreateError.classList.remove('d-none');
            }
            return;
        }

        if (quickCreateSubmitBtn) quickCreateSubmitBtn.disabled = true;

        try {
            const antiForgeryToken = form.querySelector('input[name="__RequestVerificationToken"]')?.value ?? '';
            const response = await fetch('/Teams/QuickCreate', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': antiForgeryToken
                },
                body: JSON.stringify({
                    leagueId: Number(quickLeagueSelect.value),
                    teamName,
                    stars: Number(quickStarsSelect.value)
                })
            });

            const data = await response.json();
            if (!response.ok) {
                throw new Error(data.error ?? 'Не удалось создать команду.');
            }

            catalogList?.prepend(createTeamRow(data));
            quickTeamNameInput.value = '';
            pickTeam(data.name);
        } catch (error) {
            if (quickCreateError) {
                quickCreateError.textContent = error instanceof Error
                    ? error.message
                    : 'Ошибка сети при создании команды.';
                quickCreateError.classList.remove('d-none');
            }
        } finally {
            if (quickCreateSubmitBtn) quickCreateSubmitBtn.disabled = quickLeagueSelect.disabled;
        }
    };

    form.querySelectorAll('.participant-checkbox').forEach(syncParticipantRow);
    syncCreateSubmitState();
    attachLightDismissFallback(modalEl);

    form.addEventListener('change', ({ target }) => {
        if (target === selectAllCheckbox) {
            const shouldCheck = selectAllCheckbox.checked;
            const checkboxes = [...form.querySelectorAll('.participant-checkbox')];
            let selected = 0;
            checkboxes.forEach((cb) => {
                if (shouldCheck) {
                    cb.checked = selected < MAX_PARTICIPANTS;
                    if (cb.checked) selected++;
                } else {
                    cb.checked = false;
                }
                syncParticipantRow(cb);
            });
            participantsErrorEl?.classList.add('d-none');
            syncCreateSubmitState();
        } else if (target.classList?.contains('participant-checkbox')) {
            syncParticipantRow(target);
            participantsErrorEl?.classList.add('d-none');
            syncCreateSubmitState();
        } else if (target === genderSelect) {
            form.querySelectorAll('.team-name-input').forEach((input) => {
                const pid = input.id.replace('team_', '');
                setTeamValue(pid, '');
            });
        }
    });

    form.addEventListener('click', ({ target }) => {
        const triggerBtn = target.closest('.team-picker-trigger');
        if (triggerBtn && !triggerBtn.disabled) {
            openPicker(triggerBtn);
            return;
        }

        const clearBtn = target.closest('.team-clear-trigger');
        if (clearBtn && !clearBtn.disabled) {
            setTeamValue(clearBtn.dataset.participantId, '');
        }
    });

    if (isCreateForm) {
        form.addEventListener('submit', (event) => {
            const checked = [...form.querySelectorAll('.participant-checkbox:checked')];
            if (checked.length < MIN_PARTICIPANTS || checked.length > MAX_PARTICIPANTS) {
                if (participantsErrorEl) {
                    participantsErrorEl.textContent = checked.length < MIN_PARTICIPANTS
                        ? `Выберите минимум ${MIN_PARTICIPANTS} участника.`
                        : `Выберите максимум ${MAX_PARTICIPANTS} участников.`;
                    participantsErrorEl.classList.remove('d-none');
                }
                event.preventDefault();
            }
        });
    }

    catalogList?.addEventListener('click', ({ target }) => {
        const selectBtn = target.closest('.js-select-team');
        if (selectBtn) pickTeam(selectBtn.dataset.teamName ?? '');
    });

    randomStarsMin?.addEventListener('change', () => syncStarRange(randomStarsMin));
    randomStarsMax?.addEventListener('change', () => syncStarRange(randomStarsMax));
    randomTeamBtn?.addEventListener('click', pickRandomTeam);
    searchInput?.addEventListener('input', filterTeams);
    quickCreateSubmitBtn?.addEventListener('click', handleQuickCreate);
    quickTeamNameInput?.addEventListener('keydown', (event) => {
        if (event.key === 'Enter') {
            event.preventDefault();
            handleQuickCreate();
        }
    });
}
