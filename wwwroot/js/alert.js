document.addEventListener("DOMContentLoaded", () => {

    const alerts = document.querySelectorAll(".zenith-alert");

    alerts.forEach(alert => {

        setTimeout(() => {

            const bsAlert = bootstrap.Alert.getOrCreateInstance(alert);

            bsAlert.close();

        }, 4000);

    });

});