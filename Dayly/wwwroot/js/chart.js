// Render Pie Chart
console.log("charts.js loaded ✅");

if (Chart && Chart.register && window['ChartMatrixController']) {
    Chart.register(
        window['ChartMatrixController'],
        window['ChartMatrixElement']
    );
}
window.renderPieChart = function (canvasId, labels, data, title) {
    const ctx = document.getElementById(canvasId);
    if (!ctx) return;

    // Destroy existing chart if any
    if (window[canvasId + 'Chart']) {
        window[canvasId + 'Chart'].destroy();
    }

    window[canvasId + 'Chart'] = new Chart(ctx, {
        type: 'pie',
        data: {
            labels: labels,
            datasets: [{
                data: data,
                backgroundColor: [
                    '#FF6384', '#36A2EB', '#FFCE56', '#4BC0C0', '#9966FF',
                    '#FF9F40', '#FF6384', '#C9CBCF', '#4BC0C0', '#FF6384'
                ],
                borderWidth: 2,
                borderColor: '#fff'
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: true,
            plugins: {
                legend: {
                    position: 'right',
                    labels: {
                        padding: 15,
                        font: {
                            size: 12
                        }
                    }
                },
                title: {
                    display: true,
                    text: title,
                    font: {
                        size: 16,
                        weight: 'bold'
                    }
                }
            }
        }
    });
};

// Render Bar Chart
window.renderBarChart = function (canvasId, labels, data, title) {
    const ctx = document.getElementById(canvasId);
    if (!ctx) return;

    if (window[canvasId + 'Chart']) {
        window[canvasId + 'Chart'].destroy();
    }

    window[canvasId + 'Chart'] = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: 'Count',
                data: data,
                backgroundColor: '#4CAF50',
                borderColor: '#45a049',
                borderWidth: 1
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: true,
            plugins: {
                legend: {
                    display: false
                },
                title: {
                    display: true,
                    text: title,
                    font: {
                        size: 16,
                        weight: 'bold'
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    ticks: {
                        stepSize: 1
                    }
                }
            }
        }
    });
};

// Render Line Chart
window.renderLineChart = function (canvasId, labels, data, title) {
    const ctx = document.getElementById(canvasId);
    if (!ctx) return;

    if (window[canvasId + 'Chart']) {
        window[canvasId + 'Chart'].destroy();
    }

    window[canvasId + 'Chart'] = new Chart(ctx, {
        type: 'line',
        data: {
            labels: labels,
            datasets: [{
                label: 'Average Word Count',
                data: data,
                borderColor: '#36A2EB',
                backgroundColor: 'rgba(54, 162, 235, 0.1)',
                borderWidth: 2,
                tension: 0.4,
                fill: true
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: true,
            plugins: {
                legend: {
                    display: true
                },
                title: {
                    display: true,
                    text: title,
                    font: {
                        size: 16,
                        weight: 'bold'
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: true
                }
            }
        }
    });
};

// Render Missed Days Calendar (Heatmap)
window.renderMissedDaysCalendar = function (canvasId, calendarData) {
    const ctx = document.getElementById(canvasId);
    if (!ctx) return;

    if (window[canvasId + 'Chart']) {
        window[canvasId + 'Chart'].destroy();
    }

    // Group by week
    const weeks = [];
    const days = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'];

    calendarData.forEach(item => {
        const date = new Date(item.date);
        const dayOfWeek = date.getDay();
        const weekNum = Math.floor((date - new Date(date.getFullYear(), 0, 1)) / 604800000);

        if (!weeks[weekNum]) {
            weeks[weekNum] = Array(7).fill(null);
        }
        weeks[weekNum][dayOfWeek] = item.value;
    });

    // Create matrix data for heatmap
    const matrixData = [];
    weeks.forEach((week, weekIndex) => {
        week.forEach((value, dayIndex) => {
            if (value !== null) {
                matrixData.push({
                    x: weekIndex,
                    y: dayIndex,
                    v: value
                });
            }
        });
    });

    window[canvasId + 'Chart'] = new Chart(ctx, {
        type: 'matrix',
        data: {
            datasets: [{
                label: 'Journal Entries',
                data: matrixData,
                backgroundColor: function (context) {
                    const value = context.dataset.data[context.dataIndex].v;
                    return value === 1 ? '#4CAF50' : '#ffcdd2';
                },
                borderColor: '#fff',
                borderWidth: 2,
                width: ({ chart }) => (chart.chartArea || {}).width / weeks.length - 2,
                height: ({ chart }) => (chart.chartArea || {}).height / 7 - 2
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    display: false
                },
                tooltip: {
                    callbacks: {
                        title: function () {
                            return 'Journal Activity';
                        },
                        label: function (context) {
                            const v = context.dataset.data[context.dataIndex].v;
                            return v === 1 ? 'Entry Written' : 'Missed Day';
                        }
                    }
                }
            },
            scales: {
                x: {
                    type: 'linear',
                    position: 'bottom',
                    ticks: {
                        display: false
                    },
                    grid: {
                        display: false
                    }
                },
                y: {
                    type: 'category',
                    labels: days,
                    offset: true,
                    grid: {
                        display: false
                    }
                }
            }
        }
    });
};

