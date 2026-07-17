let currentTab = 'summary';

function switchTab(tabName) {
    currentTab = tabName;
    const tabSummary = document.getElementById('tab-summary');
    const tabDetailed = document.getElementById('tab-detailed');
    const panelSummary = document.getElementById('panel-summary');
    const panelDetailed = document.getElementById('panel-detailed');
    const activeClass = "border-brand-500 text-brand-600";
    const inactiveClass = "border-transparent text-slate-500 hover:text-slate-700 hover:border-slate-300";

    if (tabName === 'summary') {
        panelSummary.classList.remove('hidden');
        panelSummary.classList.add('block');
        tabSummary.className = `whitespace-nowrap py-4 px-1 border-b-2 font-medium text-sm transition-colors ${activeClass}`;
        panelDetailed.classList.remove('block');
        panelDetailed.classList.add('hidden');
        tabDetailed.className = `whitespace-nowrap py-4 px-1 border-b-2 font-medium text-sm transition-colors ${inactiveClass}`;
    } else {
        panelDetailed.classList.remove('hidden');
        panelDetailed.classList.add('block');
        tabDetailed.className = `whitespace-nowrap py-4 px-1 border-b-2 font-medium text-sm transition-colors ${activeClass}`;
        panelSummary.classList.remove('block');
        panelSummary.classList.add('hidden');
        tabSummary.className = `whitespace-nowrap py-4 px-1 border-b-2 font-medium text-sm transition-colors ${inactiveClass}`;
    }
}

function exportPdf() {
    const month = document.querySelector('select[name="month"]').value;
    const year = document.querySelector('select[name="year"]').value;
    const url = `/Report/GeneratePdf?type=${currentTab}&month=${month}&year=${year}`;
    window.open(url, '_blank');
}