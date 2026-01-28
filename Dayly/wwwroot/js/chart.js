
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

window.renderMissedDaysCalendar = function (canvasId, calendarData) {
    const ctx = document.getElementById(canvasId);
    if (!ctx) return;

    // Get theme from MainLayout's .page element
    const isDarkTheme = document.querySelector('.page')?.classList.contains('theme-dark') ?? false;
    const textColor = isDarkTheme ? '#ccc' : '#333';
    const gridColor = isDarkTheme ? '#2b2b2b' : '#e5e5e5';

    // Destroy existing chart if it exists
    if (window[canvasId + 'Instance']) {
        window[canvasId + 'Instance'].destroy();
        window[canvasId + 'Instance'] = null;
    }

    // Transform data for Chart.js
    const labels = calendarData.map(item => {
        const date = new Date(item.date);
        return date.toLocaleDateString('en-US', { month: 'short', day: 'numeric' });
    });

    const data = calendarData.map(item => item.value);

    // Create background colors based on value (0 = missed, 1 = completed)
    const backgroundColors = calendarData.map(item => {
        if (item.value === 1) {
            return 'rgba(34, 197, 94, 0.8)'; // Green for completed
        } else {
            return 'rgba(239, 68, 68, 0.8)'; // Red for missed
        }
    });

    window[canvasId + 'Instance'] = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: 'Activity',
                data: data,
                backgroundColor: backgroundColors,
                borderWidth: 0,
                barPercentage: 0.9,
                categoryPercentage: 0.9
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
                    backgroundColor: isDarkTheme ? '#1a1a1a' : '#fff',
                    titleColor: textColor,
                    bodyColor: textColor,
                    borderColor: gridColor,
                    borderWidth: 1,
                    callbacks: {
                        label: function (context) {
                            return context.parsed.y === 1 ? 'Entry Created' : 'Missed';
                        }
                    }
                }
            },
            scales: {
                x: {
                    ticks: {
                        color: textColor,
                        maxRotation: 45,
                        minRotation: 45,
                        autoSkip: true,
                        maxTicksLimit: 20
                    },
                    grid: {
                        display: false
                    }
                },
                y: {
                    display: false,
                    max: 1
                }
            }
        }
    });
};

window.destroyCharts = function () {
    if (moodChartInstance) {
        moodChartInstance.destroy();
        moodChartInstance = null;
    }
    if (wordCountChartInstance) {
        wordCountChartInstance.destroy();
        wordCountChartInstance = null;
    }
};