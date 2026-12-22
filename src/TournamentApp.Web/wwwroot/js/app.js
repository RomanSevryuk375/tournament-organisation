import { initDropdowns } from './dropdowns.js';
import { initModals } from './modals.js';
import { initMobileNavigation } from './navigation.js';
import { initCollapsibleFilters, initCollapsibleGroups } from './filters.js';
import { initTabs } from './tabs.js';
import { initTeamPicker } from './team-picker.js';

initDropdowns();
initModals(initTeamPicker);
initMobileNavigation();
initCollapsibleFilters();
initCollapsibleGroups();
initTabs();
initTeamPicker(document);
