using 'main.bicep'

// Prostredie dev. Zmeňte hodnoty na vlastné a zmenu commitnite.
// webAppName musí byť globálne jedinečný (iba malé písmená, číslice a pomlčky).
param resourceGroupName = 'rg-fmfi-devops-kasvoepav'
param webAppName = 'fmfi-devops-kasvoepav-2026'
param location = 'polandcentral'

param tags = {
  course: 'fmfi-devops'
  managedBy: 'bicep'
  environment: 'dev'
}
