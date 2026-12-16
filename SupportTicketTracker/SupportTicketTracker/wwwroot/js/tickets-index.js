
(function () {
    'use strict';

    const apiUrl = '/api/tickets';

    // HTML elements
    const tableBody = document.getElementById('ticketTableBody');
    const searchInput = document.getElementById('searchInput');
    const statusFilter = document.getElementById('statusFilter');
    const loadingMessage = document.getElementById('loadingMessage');
    const errorMessage = document.getElementById('errorMessage');
    const emptyMessage = document.getElementById('emptyMessage');

    // Check elements exist
    if (
        !tableBody ||
        !searchInput ||
        !statusFilter ||
        !loadingMessage ||
        !errorMessage ||
        !emptyMessage
    ) {
        console.error('Required ticket page elements were not found.');
        return;
    }

    const searchBox = searchInput;
    const statusDropdown = statusFilter;

    let debounceTimer = 0;

    // Blazor JavaScript bridge
    window.ticketSummary = {
        dotNetReference: null,

        register: function (reference) {
            console.log("Blazor summary registered");
            this.dotNetReference = reference;
        },

        refresh: async function () {
            if (!this.dotNetReference) {
                console.error("Blazor reference is not registered");
                return;
            }

            try {
                console.log("Refreshing Blazor summary...");

                await this.dotNetReference.invokeMethodAsync(
                    'RefreshFromJavaScript'
                );

                console.log("Blazor summary refreshed successfully");
            }
            catch (error) {
                console.error("Blazor refresh error:", error);
            }
        }
    };

    // Priority CSS class
    function getPriorityClass(priority) {
        switch (priority) {
            case 'Low':
                return 'priority-low';
            case 'Medium':
                return 'priority-medium';
            case 'High':
                return 'priority-high';
            default:
                return '';
        }
    }

    // Status CSS class
    function getStatusClass(status) {
        switch (status) {
            case 'Open':
                return 'status-open';
            case 'InProgress':
                return 'status-progress';
            case 'Closed':
                return 'status-closed';
            default:
                return '';
        }
    }

    // Add table cell
    function addCell(row, value) {
        const cell = document.createElement('td');
        cell.textContent = value ?? '';
        row.appendChild(cell);
        return cell;
    }

    // Load tickets
    async function loadTickets() {
        loadingMessage.style.display = 'block';
        errorMessage.style.display = 'none';
        emptyMessage.style.display = 'none';

        // Clear previous rows to prevent duplicates
        tableBody.replaceChildren();

        const params = new URLSearchParams();

        const search = searchBox.value.trim();
        const status = statusDropdown.value;

        if (search) {
            params.append('search', search);
        }

        if (status) {
            params.append('status', status);
        }

        try {
            const response = await fetch(
                `${apiUrl}?${params.toString()}`
            );

            if (!response.ok) {
                throw new Error('Unable to fetch tickets.');
            }

            const tickets = await response.json();

            if (!Array.isArray(tickets) || tickets.length === 0) {
                emptyMessage.style.display = 'block';
                return;
            }

            tickets.forEach(function (ticket) {
                const row = document.createElement('tr');

                // ID
                addCell(row, ticket.id);

                // Title
                addCell(row, ticket.title);

                // Customer email
                addCell(row, ticket.customerEmail);

                // Priority
                const priorityCell = document.createElement('td');
                const priorityBadge = document.createElement('span');

                priorityBadge.className =
                    'priority-badge ' +
                    getPriorityClass(ticket.priority);

                priorityBadge.textContent = ticket.priority ?? '';

                priorityCell.appendChild(priorityBadge);
                row.appendChild(priorityCell);

                // Status dropdown
                const statusCell = document.createElement('td');
                const statusSelect = document.createElement('select');

                statusSelect.className =
                    'form-select form-select-sm status-select';

                const statuses = [
                    { value: 'Open', text: 'Open' },
                    { value: 'InProgress', text: 'In Progress' },
                    { value: 'Closed', text: 'Closed' }
                ];

                statuses.forEach(function (item) {
                    const option = document.createElement('option');
                    option.value = item.value;
                    option.textContent = item.text;
                    statusSelect.appendChild(option);
                });

                statusSelect.value = ticket.status;
                statusSelect.disabled = ticket.status === 'Closed';

                statusSelect.classList.add(
                    getStatusClass(ticket.status)
                );

                // Update ticket status without page refresh
                statusSelect.addEventListener('change', async function () {
                    const newStatus = statusSelect.value;

                    statusSelect.disabled = true;
                    errorMessage.style.display = 'none';

                    try {
                        const updateResponse = await fetch(
                            `${apiUrl}/${ticket.id}/status`,
                            {
                                method: 'PATCH',
                                headers: {
                                    'Content-Type': 'application/json'
                                },
                                body: JSON.stringify({
                                    status: newStatus
                                })
                            }
                        );

                        if (!updateResponse.ok) {
                            throw new Error(
                                updateResponse.status === 409
                                    ? 'Closed tickets cannot be updated.'
                                    : 'Status update failed.'
                            );
                        }

                        // Refresh Blazor status summary
                        await window.ticketSummary.refresh();

                        // Reload table data without browser reload
                        await loadTickets();
                    }
                    catch (error) {
                        const message = error instanceof Error
                            ? error.message
                            : 'Status update failed.';

                        alert(message);

                        // Restore original ticket data
                        await loadTickets();
                    }
                });

                statusCell.appendChild(statusSelect);
                row.appendChild(statusCell);

                // Created date
                const createdDate = ticket.createdDate
                    ? new Date(ticket.createdDate).toLocaleString()
                    : '';

                addCell(row, createdDate);

                // Details link
                const actionCell = document.createElement('td');
                const detailsLink = document.createElement('a');

                detailsLink.href =
                    `/Tickets/Details/${ticket.id}`;

                detailsLink.className =
                    'btn btn-sm btn-outline-primary';

                detailsLink.textContent = 'View';

                actionCell.appendChild(detailsLink);
                row.appendChild(actionCell);

                tableBody.appendChild(row);
            });
        }
        catch (error) {
            errorMessage.textContent = error instanceof Error
                ? error.message
                : 'Unable to load tickets. Please try again.';

            errorMessage.style.display = 'block';
        }
        finally {
            loadingMessage.style.display = 'none';
        }
    }

    // Search with 400ms debounce
    searchBox.addEventListener('input', function () {
        window.clearTimeout(debounceTimer);

        debounceTimer = window.setTimeout(function () {
            loadTickets();
        }, 400);
    });

    // Filter by status
    statusDropdown.addEventListener('change', function () {
        loadTickets();
    });

    // Initial load
    loadTickets();

})();
