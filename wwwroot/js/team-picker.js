const $id = (id) => document.getElementById(id);

const form = $id('createTournamentForm');
const modalEl = $id('teamPickerModal');

if (form && modalEl) {
    const modal = bootstrap.Modal.getOrCreateInstance(modalEl);
    const genderSelect = $id('Gender');
    const searchInput = $id('teamSearchInput');
    const catalogList = $id('teamCatalogList');
    const catalogStatus = $id('teamCatalogStatus');
    const randomStarsMin = $id('randomStarsMin');
    const randomStarsMax = $id('randomStarsMax');
    const randomTeamBtn = $id('randomTeamBtn');
    const randomTeamError = $id('randomTeamError');
    const quickLeagueSelect = $id('quickLeagueSelect');
    const quickTeamNameInput = $id('quickTeamNameInput');
    const quickStarsSelect = $id('quickStarsSelect');
    const quickCreateForm = $id('quickCreateTeamForm');
    const quickCreateError = $id('quickCreateError');
    const quickCreateSubmitBtn = $id('quickCreateSubmitBtn');

    let activeParticipantId = null;

    const syncParticipantRow = (checkbox) => {
        const { value, checked } = checkbox;
        $id(`team_${value}`).disabled = !checked;
        $id(`pick_team_${value}`).disabled = !checked;
    };

    const pickTeam = (teamName) => {
        if (activeParticipantId) {
            $id(`team_${activeParticipantId}`).value = teamName;
        }
        modal.hide();
    };

    const filterTeams = () => {
        const gender = genderSelect.value;
        const query = searchInput.value.trim().toLowerCase();
        const items = [...catalogList.querySelectorAll('.team-item')];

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

        catalogStatus.textContent = totalInGender === 0
            ? 'В справочнике пока нет команд для этой категории.'
            : visibleCount === 0
                ? 'По вашему запросу команды не найдены.'
                : `Найдено команд: ${visibleCount}`;
    };

    const filterLeagues = () => {
        const gender = genderSelect.value;
        const options = [...quickLeagueSelect.options];

        for (const option of options) {
            const hidden = option.dataset.gender !== gender;
            option.hidden = hidden;
            option.disabled = hidden;
        }

        const firstAvailable = options.find((option) => !option.disabled);
        quickLeagueSelect.value = firstAvailable?.value ?? '';
        quickLeagueSelect.disabled = !firstAvailable;
        quickCreateSubmitBtn.disabled = !firstAvailable;
        $id('quickNoLeaguesHint').classList.toggle('d-none', Boolean(firstAvailable));
    };

    const syncStarRange = (changedSelect) => {
        const minVal = Number(randomStarsMin.value);
        const maxVal = Number(randomStarsMax.value);
        if (minVal > maxVal) {
            if (changedSelect === randomStarsMin) {
                randomStarsMax.value = randomStarsMin.value;
            } else {
                randomStarsMin.value = randomStarsMax.value;
            }
        }
        randomTeamError.classList.add('d-none');
    };

    const pickRandomTeam = () => {
        randomTeamError.classList.add('d-none');

        const minStars = Number(randomStarsMin.value);
        const maxStars = Number(randomStarsMax.value);
        const gender = genderSelect.value;
        const query = searchInput.value.trim().toLowerCase();

        const candidates = [...catalogList.querySelectorAll('.team-item')].filter((item) => {
            const stars = Number(item.dataset.stars);
            const matchesGender = item.dataset.gender === gender;
            const matchesQuery = !query || (item.dataset.search ?? '').includes(query);
            return matchesGender && matchesQuery && stars >= minStars && stars <= maxStars;
        });

        if (candidates.length === 0) {
            randomTeamError.textContent = `Нет команд в диапазоне от ${minStars.toFixed(1)} до ${maxStars.toFixed(1)} ★.`;
            randomTeamError.classList.remove('d-none');
            return;
        }

        const takenByOthers = new Set(
            [...form.querySelectorAll('.participant-checkbox:checked')]
                .map((cb) => cb.value)
                .filter((id) => id !== activeParticipantId)
                .map((id) => $id(`team_${id}`).value.trim())
                .filter(Boolean)
        );

        const available = candidates.filter((item) => !takenByOthers.has(item.dataset.teamName ?? ''));
        const pool = available.length > 0 ? available : candidates;
        const chosen = pool[Math.floor(Math.random() * pool.length)];

        pickTeam(chosen.dataset.teamName ?? '');
    };

    const createTeamRow = ({ name, countryName, leagueName, stars, gender }) => {
        const row = document.createElement('div');
        row.className = 'list-group-item d-flex justify-content-between align-items-center gap-2 team-item';
        row.dataset.gender = String(gender);
        row.dataset.stars = Number(stars).toFixed(1);
        row.dataset.teamName = name;
        row.dataset.search = `${name} ${countryName} ${leagueName}`.toLowerCase();

        const info = document.createElement('div');
        const titleEl = Object.assign(document.createElement('div'), {
            className: 'fw-medium',
            textContent: name
        });
        const metaEl = Object.assign(document.createElement('div'), {
            className: 'small text-muted',
            textContent: `${countryName} · ${leagueName}`
        });
        info.append(titleEl, metaEl);

        const actions = document.createElement('div');
        actions.className = 'd-flex align-items-center gap-2 flex-shrink-0';

        const starsBadge = Object.assign(document.createElement('span'), {
            className: 'badge bg-warning text-dark',
            textContent: `${Number(stars).toFixed(1)} ★`
        });
        const selectBtn = Object.assign(document.createElement('button'), {
            type: 'button',
            className: 'btn btn-primary btn-sm js-select-team',
            textContent: 'Выбрать'
        });
        selectBtn.dataset.teamName = name;

        actions.append(starsBadge, selectBtn);
        row.append(info, actions);
        return row;
    };

    const openPicker = (triggerBtn) => {
        activeParticipantId = triggerBtn.dataset.participantId ?? null;
        $id('teamPickerGenderBadge').textContent = genderSelect.selectedOptions[0]?.text ?? '';
        $id('teamPickerParticipantLabel').textContent = `Участник: ${triggerBtn.dataset.participantName ?? ''}`;

        searchInput.value = '';
        randomTeamError.classList.add('d-none');
        quickCreateError.classList.add('d-none');
        $id('quickCreateDetails').open = false;

        filterLeagues();
        filterTeams();
        modal.show();
    };

    const handleQuickCreate = async (event) => {
        event.preventDefault();
        quickCreateError.classList.add('d-none');
        quickCreateSubmitBtn.disabled = true;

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
                    teamName: quickTeamNameInput.value.trim(),
                    stars: Number(quickStarsSelect.value)
                })
            });

            const data = await response.json();
            if (!response.ok) {
                throw new Error(data.error ?? 'Не удалось создать команду.');
            }

            catalogList.prepend(createTeamRow(data));
            quickTeamNameInput.value = '';
            pickTeam(data.name);
        } catch (error) {
            quickCreateError.textContent = error instanceof Error ? error.message : 'Ошибка сети при создании команды.';
            quickCreateError.classList.remove('d-none');
        } finally {
            quickCreateSubmitBtn.disabled = quickLeagueSelect.disabled;
        }
    };

    form.querySelectorAll('.participant-checkbox').forEach(syncParticipantRow);

    form.addEventListener('change', ({ target }) => {
        if (target.classList.contains('participant-checkbox')) {
            syncParticipantRow(target);
        } else if (target === genderSelect) {
            form.querySelectorAll('.team-name-input').forEach((input) => {
                input.value = '';
            });
        }
    });

    form.addEventListener('click', ({ target }) => {
        const triggerBtn = target.closest('.team-picker-trigger');
        if (triggerBtn) openPicker(triggerBtn);
    });

    form.addEventListener('submit', (event) => {
        const checked = [...form.querySelectorAll('.participant-checkbox:checked')];
        if (checked.length < 3 || checked.length > 5) {
            alert(checked.length < 3 ? 'Выберите минимум 3 участника' : 'Выберите максимум 5 участников');
            event.preventDefault();
            return;
        }

        const missingTeam = checked.find((checkbox) => !$id(`team_${checkbox.value}`).value.trim());
        if (missingTeam) {
            alert('Выберите команду из справочника для каждого участника');
            event.preventDefault();
            $id(`pick_team_${missingTeam.value}`)?.focus();
        }
    });

    catalogList.addEventListener('click', ({ target }) => {
        const selectBtn = target.closest('.js-select-team');
        if (selectBtn) pickTeam(selectBtn.dataset.teamName ?? '');
    });

    randomStarsMin.addEventListener('change', () => syncStarRange(randomStarsMin));
    randomStarsMax.addEventListener('change', () => syncStarRange(randomStarsMax));
    randomTeamBtn.addEventListener('click', pickRandomTeam);

    searchInput.addEventListener('input', filterTeams);
    modalEl.addEventListener('shown.bs.modal', () => searchInput.focus());
    quickCreateForm.addEventListener('submit', handleQuickCreate);
}
