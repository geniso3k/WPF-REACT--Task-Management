import List from "@mui/material/List";
import ListItem from "@mui/material/ListItem";
import ListItemText from "@mui/material/ListItemText";
import Button from "@mui/material/Button";
import DeleteIcon from "@mui/icons-material/Delete";

export default function TouteTaches({ tasks, demander }) {
  return (
    <div>
      <h2>Mes tâches</h2>

      {tasks.length === 0 && <p>Aucune tâche</p>}

      <List>
        {tasks.map(task => (
          <ListItem
            key={task.Id}
            secondaryAction={
              <Button
                startIcon={<DeleteIcon />}
                variant="outlined"
                size="small"
                color="error"
                onClick={() => demander("deleteTask", task.Id)}
              >
                Supprimer
              </Button>
            }
          >
            <ListItemText primary={task.Title} />
          </ListItem>
        ))}
      </List>
    </div>
  );
}
