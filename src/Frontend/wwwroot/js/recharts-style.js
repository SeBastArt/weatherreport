// Recharts-style chart implementation for Blazor
window.drawRechartsStyleChart = function (elementId, data, color, options = {}) {
    const element = document.getElementById(elementId);
    if (!element || !data || data.length === 0) return;

    const width = element.offsetWidth;
    const height = element.offsetHeight;
    const margin = {top: 10, right: 10, left: 40, bottom: 30};
    const chartWidth = width - margin.left - margin.right;
    const chartHeight = height - margin.top - margin.bottom;

    // Clear existing content
    element.innerHTML = '';

    // Create container
    const container = document.createElement('div');
    container.style.position = 'relative';
    container.style.width = '100%';
    container.style.height = '100%';
    container.style.overflow = 'visible';

    // Create SVG
    const svg = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
    svg.setAttribute('width', width);
    svg.setAttribute('height', height);
    svg.setAttribute('viewBox', `0 0 ${width} ${height}`);
    svg.style.overflow = 'visible';

    // Calculate scales
    const xScale = chartWidth / (data.length - 1);
    const minY = Math.min(...data.map(d => d.temp)) - 1;
    const maxY = Math.max(...data.map(d => d.temp)) + 1;
    const yRange = maxY - minY;
    const yScale = chartHeight / yRange;

    // Create gradient
    const defs = document.createElementNS('http://www.w3.org/2000/svg', 'defs');
    const gradient = document.createElementNS('http://www.w3.org/2000/svg', 'linearGradient');
    gradient.setAttribute('id', `area-gradient-${elementId}`);
    gradient.setAttribute('x1', '0');
    gradient.setAttribute('y1', '0');
    gradient.setAttribute('x2', '0');
    gradient.setAttribute('y2', '1');

    const stop1 = document.createElementNS('http://www.w3.org/2000/svg', 'stop');
    stop1.setAttribute('offset', '5%');
    stop1.setAttribute('stop-color', color);
    stop1.setAttribute('stop-opacity', '0.2');

    const stop2 = document.createElementNS('http://www.w3.org/2000/svg', 'stop');
    stop2.setAttribute('offset', '95%');
    stop2.setAttribute('stop-color', color);
    stop2.setAttribute('stop-opacity', '0.05');

    gradient.appendChild(stop1);
    gradient.appendChild(stop2);
    defs.appendChild(gradient);
    svg.appendChild(defs);

    // Create Y-axis with ticks and labels (like Recharts)
    const yAxisGroup = document.createElementNS('http://www.w3.org/2000/svg', 'g');
    const numYTicks = 5;

    for (let i = 0; i <= numYTicks; i++) {
        const value = minY + (yRange * i / numYTicks);
        const y = margin.top + chartHeight - ((value - minY) * yScale);

        // Y-axis label
        const label = document.createElementNS('http://www.w3.org/2000/svg', 'text');
        label.setAttribute('x', margin.left - 8);
        label.setAttribute('y', y);
        label.setAttribute('text-anchor', 'end');
        label.setAttribute('dominant-baseline', 'middle');
        label.setAttribute('font-size', '12');
        label.setAttribute('fill', '#64748b');
        label.setAttribute('font-weight', '500');
        label.textContent = `${Math.round(value)}°`;
        yAxisGroup.appendChild(label);

        // Grid line (subtle)
        if (i > 0 && i < numYTicks) {
            const gridLine = document.createElementNS('http://www.w3.org/2000/svg', 'line');
            gridLine.setAttribute('x1', margin.left);
            gridLine.setAttribute('y1', y);
            gridLine.setAttribute('x2', margin.left + chartWidth);
            gridLine.setAttribute('y2', y);
            gridLine.setAttribute('stroke', '#f1f5f9');
            gridLine.setAttribute('stroke-width', '1');
            yAxisGroup.appendChild(gridLine);
        }
    }

    svg.appendChild(yAxisGroup);

    // Create path data for area and line
    let pathData = '';
    let areaData = '';
    const points = [];

    data.forEach((point, index) => {
        const x = margin.left + (index * xScale);
        const y = margin.top + chartHeight - ((point.temp - minY) * yScale);
        points.push({x, y, originalData: point});

        if (index === 0) {
            pathData += `M ${x} ${y}`;
            areaData += `M ${x} ${margin.top + chartHeight} L ${x} ${y}`;
        } else {
            pathData += ` L ${x} ${y}`;
            areaData += ` L ${x} ${y}`;
        }
    });

    // Close area path
    const lastX = margin.left + ((data.length - 1) * xScale);
    areaData += ` L ${lastX} ${margin.top + chartHeight} Z`;

    // Create area path
    const areaPath = document.createElementNS('http://www.w3.org/2000/svg', 'path');
    areaPath.setAttribute('d', areaData);
    areaPath.setAttribute('fill', `url(#area-gradient-${elementId})`);
    svg.appendChild(areaPath);

    // Create line path
    const linePath = document.createElementNS('http://www.w3.org/2000/svg', 'path');
    linePath.setAttribute('d', pathData);
    linePath.setAttribute('stroke', color);
    linePath.setAttribute('stroke-width', '3');
    linePath.setAttribute('fill', 'none');
    linePath.setAttribute('stroke-linecap', 'round');
    linePath.setAttribute('stroke-linejoin', 'round');
    svg.appendChild(linePath);

    // Add invisible overlay for hover detection
    const overlay = document.createElementNS('http://www.w3.org/2000/svg', 'rect');
    overlay.setAttribute('x', margin.left);
    overlay.setAttribute('y', margin.top);
    overlay.setAttribute('width', chartWidth);
    overlay.setAttribute('height', chartHeight);
    overlay.setAttribute('fill', 'transparent');
    overlay.style.cursor = 'crosshair';

    // Tooltip element with better positioning
    const tooltip = document.createElement('div');
    tooltip.style.position = 'absolute';
    tooltip.style.backgroundColor = '#1e293b';
    tooltip.style.color = 'white';
    tooltip.style.padding = '8px 12px';
    tooltip.style.borderRadius = '8px';
    tooltip.style.fontSize = '12px';
    tooltip.style.lineHeight = '1.4';
    tooltip.style.pointerEvents = 'none';
    tooltip.style.zIndex = '1000';
    tooltip.style.boxShadow = '0 4px 6px -1px rgba(0, 0, 0, 0.1), 0 2px 4px -1px rgba(0, 0, 0, 0.06)';
    tooltip.style.border = '1px solid #475569';
    tooltip.style.display = 'none';
    tooltip.style.transform = 'translate(-50%, -100%)';
    tooltip.style.whiteSpace = 'nowrap';
    tooltip.style.marginTop = '-8px';
    container.appendChild(tooltip);

    // Active dot
    const activeDot = document.createElementNS('http://www.w3.org/2000/svg', 'circle');
    activeDot.setAttribute('r', '6');
    activeDot.setAttribute('fill', 'white');
    activeDot.setAttribute('stroke', color);
    activeDot.setAttribute('stroke-width', '2');
    activeDot.style.display = 'none';
    svg.appendChild(activeDot);

    // Mouse interaction
    overlay.addEventListener('mousemove', function (e) {
        const rect = svg.getBoundingClientRect();
        const mouseX = e.clientX - rect.left;
        const relativeX = mouseX - margin.left;

        if (relativeX >= 0 && relativeX <= chartWidth) {
            // Find closest data point
            const dataIndex = Math.round(relativeX / xScale);
            if (dataIndex >= 0 && dataIndex < points.length) {
                const point = points[dataIndex];

                // Show active dot
                activeDot.setAttribute('cx', point.x);
                activeDot.setAttribute('cy', point.y);
                activeDot.style.display = 'block';

                // Show tooltip
                tooltip.style.display = 'block';
                tooltip.style.left = `${point.x}px`;
                tooltip.style.top = `${point.y - 10}px`;

                // Set tooltip content as plain text
                tooltip.textContent = `${dataIndex}:00 Uhr - ${point.originalData.temp.toFixed(1)}°C`;
            }
        }
    });

    overlay.addEventListener('mouseleave', function () {
        activeDot.style.display = 'none';
        tooltip.style.display = 'none';
    });

    svg.appendChild(overlay);
    container.appendChild(svg);
    element.appendChild(container);
};