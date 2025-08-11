// Simple SVG-based chart implementation
window.drawSimpleChart = function (elementId, data, color) {
    const element = document.getElementById(elementId);
    if (!element || !data || data.length === 0) return;

    const width = element.offsetWidth;
    const height = element.offsetHeight;
    const padding = 20;
    const chartWidth = width - (padding * 2);
    const chartHeight = height - (padding * 2);

    // Clear existing content
    element.innerHTML = '';

    // Create SVG
    const svg = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
    svg.setAttribute('width', width);
    svg.setAttribute('height', height);
    svg.setAttribute('viewBox', `0 0 ${width} ${height}`);

    // Calculate scales
    const xScale = chartWidth / (data.length - 1);
    const minY = Math.min(...data.map(d => d.y)) - 1;
    const maxY = Math.max(...data.map(d => d.y)) + 1;
    const yRange = maxY - minY;
    const yScale = chartHeight / yRange;

    // Create gradient
    const defs = document.createElementNS('http://www.w3.org/2000/svg', 'defs');
    const gradient = document.createElementNS('http://www.w3.org/2000/svg', 'linearGradient');
    gradient.setAttribute('id', `gradient-${elementId}`);
    gradient.setAttribute('x1', '0%');
    gradient.setAttribute('y1', '0%');
    gradient.setAttribute('x2', '0%');
    gradient.setAttribute('y2', '100%');

    const stop1 = document.createElementNS('http://www.w3.org/2000/svg', 'stop');
    stop1.setAttribute('offset', '0%');
    stop1.setAttribute('style', `stop-color:${color};stop-opacity:0.2`);

    const stop2 = document.createElementNS('http://www.w3.org/2000/svg', 'stop');
    stop2.setAttribute('offset', '100%');
    stop2.setAttribute('style', `stop-color:${color};stop-opacity:0.05`);

    gradient.appendChild(stop1);
    gradient.appendChild(stop2);
    defs.appendChild(gradient);
    svg.appendChild(defs);

    // Create path data
    let pathData = '';
    let areaData = '';

    data.forEach((point, index) => {
        const x = padding + (index * xScale);
        const y = padding + chartHeight - ((point.y - minY) * yScale);

        if (index === 0) {
            pathData += `M ${x} ${y}`;
            areaData += `M ${x} ${padding + chartHeight} L ${x} ${y}`;
        } else {
            pathData += ` L ${x} ${y}`;
            areaData += ` L ${x} ${y}`;
        }
    });

    // Close area path
    const lastX = padding + ((data.length - 1) * xScale);
    areaData += ` L ${lastX} ${padding + chartHeight} Z`;

    // Create area path
    const areaPath = document.createElementNS('http://www.w3.org/2000/svg', 'path');
    areaPath.setAttribute('d', areaData);
    areaPath.setAttribute('fill', `url(#gradient-${elementId})`);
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

    // Add data points
    data.forEach((point, index) => {
        const x = padding + (index * xScale);
        const y = padding + chartHeight - ((point.y - minY) * yScale);

        const circle = document.createElementNS('http://www.w3.org/2000/svg', 'circle');
        circle.setAttribute('cx', x);
        circle.setAttribute('cy', y);
        circle.setAttribute('r', '0');
        circle.setAttribute('fill', 'white');
        circle.setAttribute('stroke', color);
        circle.setAttribute('stroke-width', '2');
        circle.setAttribute('opacity', '0');

        // Add hover effect
        circle.addEventListener('mouseenter', function () {
            this.setAttribute('r', '6');
            this.setAttribute('opacity', '1');

            // Show tooltip
            const tooltip = document.createElement('div');
            tooltip.className = 'absolute bg-gray-900 text-white px-2 py-1 rounded text-sm pointer-events-none z-10';
            tooltip.textContent = `${point.y.toFixed(1)}°C`;
            tooltip.style.left = `${x - 20}px`;
            tooltip.style.top = `${y - 35}px`;
            tooltip.id = `tooltip-${elementId}-${index}`;
            element.appendChild(tooltip);
        });

        circle.addEventListener('mouseleave', function () {
            this.setAttribute('r', '0');
            this.setAttribute('opacity', '0');

            // Remove tooltip
            const tooltip = document.getElementById(`tooltip-${elementId}-${index}`);
            if (tooltip) tooltip.remove();
        });

        svg.appendChild(circle);
    });

    element.appendChild(svg);
};