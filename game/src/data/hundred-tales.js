// Adapted from the author's Twine story The Hundredth Flame (Harlowe).
// The main passages carry the fiction; each source note belongs to the historian.
(() => {
  const foster = 'Michael Dylan Foster, Pandemonium and Parade (2009), ch. 2';
  const toEpilogue = () => [{ text: 'The end', to: 'epilogue' }];

  window.HundredTales = {
    start: 'intro',
    record: {
      id: 'hundred',
      title: 'The Hundredth Flame',
      place: 'Edo',
      year: '1776',
      art: 'candle-game',
      motion: 'flame',
      source: foster + ', pp. 52–55, 57.',
      documented: 'A 1718 text gives rules for the lamp game. A 1677 collection already tells the Bishū tanuki story. In 1776 Akinari publishes Ugetsu monogatari and Sekien issues his first illustrated yōkai catalog. The evening you just played is fictional.',
      question: 'At the review desk in 1912, you have the rule about the last light and a tale people passed from mouth to mouth. What should a later reader find when they look up the lamp game?',
      outcomes: {
        superstition: {
          art: 'lantern-oiwa', motion: 'flame',
          action: 'Flag the promise of a monster for suppression',
          scene: 'You copy the warning about the last light onto a slip. The next clerk finds it under dangerous beliefs and asks who came to harm. Your slip gives him a prediction and nobody he can name. The invitation to tell a good story drops out of the file.',
          source: foster + ', pp. 52–53 (the 1718 rule and the game as recreation). The desk exchange is fictional.',
          delta: [-1, -1]
        },
        religion: {
          action: 'Refer the lamp ceremony for religious registration',
          scene: 'You copy down how to prepare the lamps. A reviewer draws a box for the name of the religious association. You can fill a line with directions for the wicks. The accounts give you no congregation to put in the box.',
          source: foster + ', pp. 52–53 (rules and participants). The registration referral is fictional.',
          delta: [-1, -1]
        },
        state: {
          action: 'Recommend the gathering as a public test of courage',
          scene: 'You put the account of warrior courage at the head of your proposal. Your reader asks which authority sponsors the rite. All you can point to on the next page are friends inviting one another over for a fright.',
          source: foster + ', p. 53 (a possible warrior origin and the game’s recreational setting). The public-rite proposal is fictional.',
          delta: [-1, -2]
        },
        folklore: {
          action: 'Archive the rules with a teller’s version',
          scene: 'You give the rule and the story separate entries, then cross-reference them. A reader can find both the thing people expected and the words they used to bring it into the room. How the teller timed the last sentence still slips away.',
          source: foster + ', pp. 53–55 (oral performance, printed collections and changing tales). The archive entries are fictional.',
          delta: [1, 1]
        }
      }
    },
    // Key the return by the player's last passage before the shared epilogue.
    echoes: {
      blow: 'A later teller puts his own uncle in the samurai’s bed. You almost pass over the story until he reaches the animal with three wounds. Which part belongs under “tanuki,” and where will the uncle’s name go?',
      invent: 'At a second table someone points to Ōshū on a map. That is where the long neck drains a farmer’s lamp, she says. You remember the exact moment you thought it up. A place-name now gives the tale the sound of testimony.',
      stop: 'A guest tells the next room about your last wick. She pauses where the monster ought to appear. Her new listeners invent three different things that could have come through the door you left lit.',
      bookstall: 'A reader brings back your printed collection with a page folded down. He wants another book with a creature like this one. He knows which marks to look for in a picture. He has never heard the friend who told it to you.',
      private: 'A stranger taps out a knock on the floor, the same one your friend counted out with his knuckles. When you ask where he heard it, he gives you the name of a third host. Your bookseller still has no permission to print the tale.'
    },
    nodes: {
      intro: {
        title: 'The Hundredth Flame',
        scene: 'Edo, summer 1776',
        art: 'candle-game',
        motion: 'flame',
        body: [
          'It’s too hot to sleep. You invite nine friends over to scare each other instead. You set a hundred wicks burning behind blue paper and hide every weapon in the house. One guest wants to know why a perfectly harmless game starts with somebody hiding his sword.',
          'The game is hyaku-monogatari, “one hundred stories.” For every scary story someone tells, you put out one light. When the last one goes out, a monster is supposed to come. At first, everyone laughs at that part.',
          'Now you have heard ninety-nine stories. Smoke hangs in the room. In the light of the last wick, you can just make out the face of the friend who nudges your knee. “Well? Your turn.”'
        ],
        source: foster + ', pp. 52–53.',
        note: 'A 1718 account sets blue paper around the lamps, calls for weapons to be hidden, and predicts a monster after the final light goes out. The host, nine guests and dialogue are fictional. Kyōsai’s illustration of the game appeared in 1890.',
        choices: [
          { text: 'Tell the hundredth tale', to: 'tell' },
          { text: 'Stop at ninety-nine', to: 'stop' },
          { text: 'Pinch out the last wick and call it a night', to: 'pinch' }
        ]
      },
      tell: {
        title: 'Tell the hundredth tale',
        scene: 'One light left',
        art: 'candle-game',
        motion: 'flame',
        body: [
          '“I’ve got one,” you say. You lean forward so everyone can hear. This buys you just enough time to wish you actually had a story ready.',
          'Across the room, the young samurai straightens up. He’s been telling everyone how brave he is. You could give him the floor. As he pushes back his sleeve, you remember the story about a samurai whose dead wife comes home.',
          'Or you could look around the room until something good occurs to you. Who here is going to ask where you heard it?'
        ],
        source: foster + ', p. 53.',
        note: 'Participants could bring their own experiences, tales heard elsewhere, stories gathered for the occasion or inventions. The choice facing this host is fictional.',
        choices: [
          { text: 'Let the samurai guest go first', to: 'guest' },
          { text: 'Retell the tale of the Bishū samurai', to: 'bishu' },
          { text: 'Make up a creature of your own', to: 'invent' }
        ]
      },
      guest: {
        title: 'Let the samurai guest go first',
        scene: 'Across the mat',
        art: 'candle-game',
        motion: 'footsteps',
        body: [
          '“They say warriors used to do this to test their courage,” the young samurai tells you. Loudly enough for the neighbors to hear, too. “Good,” you say. “You go, then.”',
          'He gives you an empty road after dark. You can almost hear the steps that follow him. He comes to a bridge. Just as he bends down to show you what waits underneath, the wick gutters. He watches it catch again. “Could we leave the light on for this bit?”',
          'Even the poet beside you laughs. You let the poor fellow finish his tea. He has no more to say about the bridge, and it’s still your turn.'
        ],
        source: foster + ', p. 53.',
        note: 'Foster describes the warrior test of courage as a possible origin and the game as popular recreation by early Tokugawa times. The guest and his unfinished bridge story belong to the fiction.',
        choices: [
          { text: 'Retell the tale of the Bishū samurai', to: 'bishu' },
          { text: 'Make up a creature of your own', to: 'invent' }
        ]
      },
      bishu: {
        title: 'Retell the tale of the Bishū samurai',
        scene: 'The hundredth story',
        art: 'tanuki',
        motion: 'mist',
        body: [
          'You set down your cup. “There’s a samurai in Bishū who lies awake every night thinking about his dead wife. One night he sets down his lamp, and there she is. Her face is made up just as he remembers. She lifts the covers to get into bed.”',
          'Someone beside you pulls their sleeve over their hand. You go on. “He catches hold of her and stabs her three times. She vanishes. His men come in with torches. They search until morning, when they see blood in the hole for the door latch.”',
          '“They find another hole, out in a grove at the northwest corner of his property. They dig. There’s an old tanuki, a raccoon dog, lying dead inside. Three stab wounds.” You give it a moment. Somebody looks over at your door.'
        ],
        source: 'Shokoku hyaku-monogatari (1677), Bishū tale, translated in ' + foster + ', pp. 53–54.',
        note: 'The returned wife, three wounds, blood at the latch and tanuki in the grove all appear in the printed tale, retold here in new words. The guests’ reactions are imagined. Yoshitoshi’s 1892 print pictures a different tanuki, the monk of Morin-ji.',
        choices: [{ text: 'Blow out the hundredth flame', to: 'blow' }]
      },
      blow: {
        title: 'Blow out the hundredth flame',
        memory: 'By the next afternoon the samurai had become a guest’s uncle. The tanuki still had three wounds.',
        scene: 'In the dark',
        art: 'tanuki',
        motion: 'flame',
        body: [
          'You lean in and blow. Someone screams. Someone laughs. In the dark it sounds like the same person. After a while a small voice says, “Can we have the lights back now?”',
          'By lamplight you count ten people again. You see empty cups, spilled tea, a perfectly ordinary door latch. You could swear you checked that latch twice.',
          'The next afternoon you hear your guest telling a neighbor that the samurai was his uncle. The neighbor has something to add. At dawn he saw something pale cross your garden. You listen for the part about the old tanuki. There it is again, with its three wounds, even after they change the samurai’s name.'
        ],
        source: foster + ', pp. 53–54.',
        note: 'Foster connects the appeal of these tales with uncertainty and describes creatures becoming recognizable through retelling. The shout, the uncle and the garden sighting are fictional outcomes.',
        choices: toEpilogue()
      },
      invent: {
        title: 'Make up a creature of your own',
        memory: 'You made up a creature to lick the oil from your lamp. The next teller knew the farmhouse where it lived.',
        scene: 'At the window',
        art: 'rokurokubi',
        motion: 'mist',
        body: [
          'You stare at the lamp. “It pokes its neck through your window while you sleep. A little farther, a little farther, until its mouth reaches the lamp. Then it licks up all your oil.” Someone asks why. “Hungry, I suppose.”',
          'Everyone turns to look at the window. You blow out the wick. A hand closes on your sleeve and stays there until somebody finds a light.',
          'Weeks later you hear a man describe a farmhouse in Ōshū. In goes a long neck through the sleeping family’s window. Out comes a tongue for the oil. “Wait,” you say. “I made that up.” He shakes his head. “My friend knows the house.” You supply the creature. He supplies the address.'
        ],
        source: foster + ', pp. 53–54.',
        note: 'Foster discusses invented tales and the movement of local lore. The oil-licking creature in this telling and the Ōshū farmhouse come from the Twine fiction. The illustration offers a comparison with Sekien’s long-necked rokurokubi, shown in an 1805 printing.',
        choices: toEpilogue()
      },
      stop: {
        title: 'Stop at ninety-nine',
        memory: 'You left one wick burning. Months later the guests still talked about what might have come through the door.',
        scene: 'The light stays on',
        art: 'candle-game',
        motion: 'flame',
        body: [
          '“Ninety-nine is plenty,” you say. The last wick keeps burning. Someone starts talking about the weather. Nine people suddenly have quite a lot to say about the heat.',
          'You see everybody out. Nothing comes through the door. For months afterward, your guests bring up the night you almost finished. They always ask the same question. “What do you think we’d have seen?”',
          'You leave them one light and no hundredth story. They keep finding things to put in the room with you.'
        ],
        source: foster + ', p. 53.',
        note: 'Foster singles out the expectation that something might appear as part of the game’s effect. The unfinished session and the guests’ later question are fictional.',
        choices: toEpilogue()
      },
      pinch: {
        title: 'Pinch out the last wick and call it a night',
        scene: 'The bookseller’s offer',
        art: 'calligraphy',
        motion: 'ink',
        body: [
          '“All right. We’re done.” You pinch out the wick. No one tells a hundredth story. In the scramble for sandals, one of your guests gets as far as the door with two left ones.',
          'You relight the lamps. The quiet man in the corner catches your sleeve. He’s a bookseller, a friend of a friend. You thought he was resting his hand in his lap. Now he shows you the little book under it.',
          'You turn the pages. Ninety-nine tales in cramped handwriting, one after another. “People would buy these,” he says. You glance at your friends. At least half of them were making things up. You hope. The bookseller holds out his money.'
        ],
        source: foster + ', pp. 53–54.',
        note: 'Publishers gathered strange tales into commercial collections. The eavesdropping bookseller, his notebook and this offer are fictional.',
        choices: [
          { text: 'Sell him the ninety-nine tales', to: 'sell' },
          { text: 'Keep the night for yourselves', to: 'private' }
        ]
      },
      sell: {
        title: 'Sell him the ninety-nine tales',
        scene: 'A few months later',
        art: 'artisans',
        motion: 'paper',
        body: [
          'You take the money. A few months later the bookseller puts a finished copy in your hands. Your evening has a cover and a price.',
          'You turn to the story your friend tells with a whistle through his teeth. The whistle is gone. For the first time you can put the creature on that page beside one from another district, two leaves farther on. Both come scratching at a door.',
          'The bookseller asks if he can have the copy back. Somebody wants to send one to a cousin across town. You hand it over. You’ve never met the cousin.'
        ],
        source: foster + ', pp. 53–54.',
        note: 'Shokoku hyaku-monogatari was a published collection by 1677. Foster describes written collections as places where readers could compare lore across localities. The sale and the printed booklet in this branch are fictional.',
        choices: [{ text: 'Visit the bookstall later in 1776', to: 'bookstall' }]
      },
      bookstall: {
        title: 'The year is 1776',
        memory: 'A stranger could buy the tale your friend told with a whistle. Nothing on the printed page told him when to whistle.',
        scene: 'An Edo bookstall',
        art: 'print-shop',
        motion: 'paper',
        body: [
          'Later that year you find your little collection at a bookstall. Beside it sits Ueda Akinari’s Ugetsu monogatari, Tales of Moonlight and Rain. A customer opens Akinari’s book to a page of writing, then picks up Toriyama Sekien’s Gazu Hyakki Yagyō.',
          'You look over his shoulder. This book gives the creatures pictures and names. Here is a tanuki standing up outside a gate. You can point it out to the customer without telling him a single story.',
          'He sets it down and reaches for your thin little book. The bookseller catches you watching. “Told you.”'
        ],
        source: foster + ', pp. 54–55, 57.',
        note: 'Akinari’s nine-story Ugetsu monogatari and Sekien’s first illustrated yōkai catalog both appeared in 1776. Foster describes Sekien’s tanuki on p. 57. The stall, conversation and third book belong to the game.',
        choices: toEpilogue()
      },
      private: {
        title: 'Keep the night for yourselves',
        memory: 'You turned the bookseller away. At the next gathering, another guest knew just when to knock on the floor.',
        scene: 'The next gathering',
        art: 'night-rain',
        motion: 'footsteps',
        body: [
          'You shake your head. “Let’s keep this one between us.” The bookseller closes his notebook and puts the money away.',
          'At another gathering, you try to recall one of the ninety-nine. Does the woman knock? Is she waiting inside already? You remember the friend who told it and the sweet cake you were eating. Your friend remembers the knocking, but he swears somebody else told the story.',
          'Then you hear that knock again. Another guest taps it out on the floor for a man who has never set foot in your house. From your side of the room, you can see him lean closer to listen.'
        ],
        source: foster + ', pp. 53–55.',
        note: 'Oral gatherings allowed storytellers to exchange lore beyond its place of origin. The closed notebook and the changing recollections are fictional.',
        choices: toEpilogue()
      },
      epilogue: {
        title: 'Epilogue',
        scene: 'Back at your window',
        art: 'night-procession',
        motion: 'mist',
        body: [
          'You try to recall the stories in order. Most of the faces and places escape you. What comes back is the feeling when one voice stops and every head turns toward the door. Fushigi, you think. Strange. How else do you describe it?',
          'You try out a tale on a friend. Halfway in, she interrupts. She knows this creature. Hers comes from a different village, and she draws it for you with one wet finger on the table. Before the picture dries, you can see just what she means.',
          'Something brushes your window. A branch, probably. You keep listening.'
        ],
        source: foster + ', pp. 54–55, 57.',
        note: 'Foster connects fushigi, the strange or mysterious, with a taste for collecting tales and giving individual yōkai recognizable forms. The host’s friend and her drawing close this fictional evening.',
        ending: 'Play again',
        choices: []
      }
    }
  };
})();
